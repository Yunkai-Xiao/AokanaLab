"""Test one multi-day challenger alongside the frozen one-day rule."""
import argparse
import json
from pathlib import Path

import numpy as np
import pandas as pd

import experiment as exp


def predict(prices, days, horizon):
    close = prices.close
    features = pd.DataFrame({f"return_{n}": close.pct_change(n) for n in (1, 7, 30, 90)})
    features["vol_30"] = close.pct_change().rolling(30).std()
    features = features.shift(2)
    label = prices.open.shift(-horizon) / prices.open - 1
    forecasts = pd.Series(index=days, dtype=float)
    for month, group in pd.Series(days, index=days).groupby(days.to_period("M")):
        # The last training outcome must be known two days before refitting.
        cutoff = month.start_time - (horizon + 2) * exp.DAY
        train = features.loc[:cutoff].dropna()
        outcome = label.loc[train.index]
        assert outcome.notna().all() and train.index[-1] + horizon * exp.DAY <= month.start_time - 2 * exp.DAY
        center, scale = train.mean(), train.std()
        matrix = ((train - center) / scale).to_numpy()
        slope = np.linalg.solve(matrix.T @ matrix + 10 * np.eye(matrix.shape[1]),
                                matrix.T @ (outcome - outcome.mean()))
        forecasts.loc[group] = ((features.loc[group] - center) / scale) @ slope + outcome.mean()
    assert np.isfinite(forecasts).all()
    return forecasts


HORIZONS = (3, 7, 14)
LOCK = exp.ROOT / "frozen_horizon.json"


def trials():
    prices = exp.load_prices(exp.HISTORY)
    assert prices.index[-1] == exp.HOLDOUT - exp.DAY
    base = exp.forecasts(prices, exp.DEV_START, prices.index[-1])
    np.testing.assert_allclose(predict(prices, base.index, 1), base.prediction, atol=1e-12, rtol=0)
    rows = []
    for horizon in HORIZONS:
        pred = predict(prices, base.index, horizon)
        weight = exp.cost_aware(pred, 2 * exp.COST)
        net, trades = exp.account(weight, base.btc_return)
        annual = net.groupby(net.index.year).agg(lambda r: exp.stats(r)["sharpe"])
        assert np.isfinite(annual).all()
        rows.append({"horizon": horizon, "trades": trades, **exp.stats(net),
                     "median_annual_sharpe": annual.median(), "exposure": weight.mean()})
    table = pd.DataFrame(rows).sort_values(["median_annual_sharpe", "trades", "horizon"],
                                            ascending=[False, True, True])
    rule = {"code_sha256": exp.digest(Path(__file__)), "one_day_lock_sha256": exp.digest(exp.LOCK),
            "horizons_tested": HORIZONS, "horizon": int(table.iloc[0].horizon), "band": 2 * exp.COST,
            "selection": "highest median annual net Sharpe, then fewer trades, then shorter horizon"}
    frozen = json.dumps(rule, indent=2) + "\n"
    if LOCK.exists() and LOCK.read_text() != frozen:
        raise ValueError("Existing horizon rule differs.")
    table.to_csv(exp.ROOT / "development_horizons.csv", index=False)
    LOCK.write_text(frozen)
    print(table.to_string(index=False))
    print("Frozen SHA256:", exp.digest(LOCK))


def evaluate():
    rule = json.loads(LOCK.read_text())
    assert exp.digest(Path(__file__)) == rule["code_sha256"]
    assert exp.digest(exp.LOCK) == rule["one_day_lock_sha256"]
    # Both rules are already fixed before this is allowed to retrieve new prices.
    exp.evaluate()
    prices = pd.concat([exp.load_prices(exp.HISTORY), exp.load_prices(exp.SNAPSHOT)])
    daily = pd.read_csv(exp.ROOT / "holdout_daily.csv", index_col="date", parse_dates=["date"])
    pred = predict(prices, daily.index, rule["horizon"])
    weight = exp.cost_aware(pred, rule["band"])
    net, trades = exp.account(weight, daily.btc_return)
    # Perturb the later history, including during a refit month.
    boundary = daily.index[len(daily) // 2]
    modified = prices.copy()
    modified.loc[boundary:] *= 1.5
    before = daily.loc[:boundary].index
    np.testing.assert_allclose(predict(modified, before, rule["horizon"]), pred.loc[before])
    original = exp.forecasts(modified, before[0], before[-1] + exp.DAY)
    np.testing.assert_allclose(original.prediction, daily.loc[before, "prediction"])
    daily["multiday_prediction"] = pred
    daily["multiday_position"] = weight
    daily["multiday_net"] = net
    daily.to_csv(exp.ROOT / "holdout_daily.csv", index_label="date")
    summary = pd.read_csv(exp.ROOT / "holdout_results.csv", index_col="strategy")
    combined = {**exp.stats(net), "trades": trades, "gross_total": (1 + weight * daily.btc_return).prod() - 1,
                "exposure": weight.mean()}
    summary.loc["multiday"] = pd.Series(combined)
    summary.to_csv(exp.ROOT / "holdout_results.csv", index_label="strategy")
    print(summary.to_string())


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("stage", choices=["freeze", "evaluate"])
    args = parser.parse_args()
    if args.stage == "freeze":
        trials()
    else:
        evaluate()
