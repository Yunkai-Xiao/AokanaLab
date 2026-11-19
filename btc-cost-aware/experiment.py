"""Cost-aware BTC/USDT timing. Run 'freeze' before 'evaluate'."""
import argparse
import hashlib
import json
from pathlib import Path

import numpy as np
import pandas as pd
import requests

ROOT = Path(__file__).resolve().parent
HISTORY = ROOT / "development_prices.csv"
LOCK = ROOT / "frozen_rule.json"
SNAPSHOT = ROOT / "holdout_prices.csv"
DAY = pd.Timedelta(days=1)
DEV_START = pd.Timestamp("2022-01-01")
HOLDOUT = pd.Timestamp("2026-01-02")
END = pd.Timestamp("2026-11-18")  # last permitted UTC opening valuation
COST = 0.0015
MULTIPLIERS = (1.0, 1.5, 2.0)
URL = "https://data-api.binance.vision/api/v3/klines"


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def load_prices(path):
    prices = pd.read_csv(path, index_col="date", parse_dates=["date"])
    assert prices.index.equals(pd.date_range(prices.index[0], prices.index[-1]))
    assert (np.isfinite(prices) & (prices > 0)).all().all()
    return prices


def forecasts(prices, start, end):
    close = prices.close
    raw = {f"return_{n}": close.pct_change(n) for n in (1, 7, 30, 90)}
    raw["vol_30"] = close.pct_change().rolling(30).std()
    features = pd.DataFrame(raw).shift(2)
    target = prices.open.shift(-1).div(prices.open).sub(1)
    days = pd.date_range(start, end - DAY)
    ledger = pd.DataFrame(index=days)
    ledger["btc_return"] = target.loc[days]
    ledger["sma200"] = (close > close.rolling(200).mean()).shift(2).loc[days].astype(float)
    for month, group in pd.Series(days, index=days).groupby(days.to_period("M")):
        # At each month start all training labels end at least two days earlier.
        train = features.loc[:month.start_time - 3 * DAY].dropna()
        y = target.loc[train.index]
        assert train.index.max() + DAY <= month.start_time - 2 * DAY
        mu, scale = train.mean(), train.std()
        z = ((train - mu) / scale).to_numpy()
        coef = np.linalg.solve(z.T @ z + 10 * np.eye(z.shape[1]), z.T @ (y - y.mean()))
        ledger.loc[group, "prediction"] = ((features.loc[group] - mu) / scale) @ coef + y.mean()
    assert np.isfinite(ledger).all().all()
    return ledger


def cost_aware(prediction, band):
    position = 0
    weights = []
    for expected in prediction:
        if expected > band:
            position = 1
        elif expected < -band:
            position = 0
        weights.append(position)
    return pd.Series(weights, index=prediction.index, dtype=float)


def account(weights, asset, cost=COST):
    # Each standalone evaluation starts and ends in cash.
    turnover = weights.diff().fillna(weights.iloc[0]).abs()
    net = (1 - cost * turnover) * (1 + weights * asset) - 1
    net.iloc[-1] = (1 + net.iloc[-1]) * (1 - cost * weights.iloc[-1]) - 1
    return net, int(turnover.sum() + weights.iloc[-1])


def stats(net):
    wealth = np.r_[1., (1 + net).cumprod()]
    return {"total": wealth[-1] - 1, "cagr": wealth[-1] ** (365.25 / len(net)) - 1,
            "sharpe": np.sqrt(365.25) * net.mean() / net.std() if net.std() else np.nan,
            "max_drawdown": (wealth / np.maximum.accumulate(wealth) - 1).min()}


def backtest(base, band):
    ledger = base.copy()
    weights = {"cost_aware": cost_aware(base.prediction, band),
               "ridge": (base.prediction > 0).astype(float), "sma200": base.sma200,
               "hold": pd.Series(1., index=base.index)}
    rows = {}
    for name, weight in weights.items():
        net, trades = account(weight, base.btc_return)
        gross = weight * base.btc_return
        rows[name] = {**stats(net), "trades": trades, "gross_total": (1 + gross).prod() - 1,
                      "exposure": weight.mean()}
        ledger[f"{name}_position"] = weight
        ledger[f"{name}_net"] = net
    return pd.DataFrame(rows).T, ledger


def freeze(prior_ledger=None):
    prices = load_prices(HISTORY)
    assert prices.index[-1] == HOLDOUT - DAY
    base = forecasts(prices, DEV_START, prices.index[-1])
    if prior_ledger:
        old = pd.read_csv(prior_ledger, index_col="date", parse_dates=["date"])
        _, replay = backtest(base, COST)
        assert old.index.equals(replay.index)
        np.testing.assert_allclose(replay[old.columns], old, rtol=0, atol=1e-12)
    trials = []
    for multiple in MULTIPLIERS:
        net, trades = account(cost_aware(base.prediction, multiple * COST), base.btc_return)
        annual = net.groupby(net.index.year).agg(lambda r: stats(r)["sharpe"])
        assert np.isfinite(annual).all()
        trials.append({"multiple": multiple, **stats(net), "trades": trades,
                       **{f"sharpe_{year}": value for year, value in annual.items()},
                       "median_annual_sharpe": annual.median()})
    scores = pd.DataFrame(trials).sort_values(
        ["median_annual_sharpe", "trades", "multiple"], ascending=[False, True, True])
    selected = float(scores.iloc[0].multiple)
    rule = {"model": "monthly expanding ridge, penalty=10", "cost": COST,
            "selected_band": selected * COST, "candidate_multipliers": MULTIPLIERS,
            "selection": "highest median annual net Sharpe, then fewer trades, then smaller band",
            "holdout_start": str(HOLDOUT.date()), "last_permitted_open": str(END.date()),
            "development_sha256": digest(HISTORY), "code_sha256": digest(Path(__file__))}
    content = json.dumps(rule, indent=2) + "\n"
    if LOCK.exists() and LOCK.read_text() != content:
        raise ValueError("Existing rule differs. Preserve this run and its holdout.")
    scores.to_csv(ROOT / "development_candidates.csv", index=False)
    summary, _ = backtest(base, selected * COST)
    summary.to_csv(ROOT / "development_results.csv")
    LOCK.write_text(content)
    print(scores.to_string(index=False))
    print(summary)
    print("Frozen SHA256:", digest(LOCK))


def evaluate():
    rule = json.loads(LOCK.read_text())
    assert rule["code_sha256"] == digest(Path(__file__)) and rule["development_sha256"] == digest(HISTORY)
    if not SNAPSHOT.exists():
        response = requests.get(URL, params={"symbol": "BTCUSDT", "interval": "1d", "limit": 1000,
                                "startTime": HOLDOUT.value // 10**6, "endTime": END.value // 10**6},
                                timeout=30)
        response.raise_for_status()
        rows = [(pd.to_datetime(r[0], unit="ms"), float(r[1]), float(r[4])) for r in response.json()]
        fresh = pd.DataFrame(rows, columns=["date", "open", "close"]).set_index("date")
        assert fresh.index.equals(pd.date_range(HOLDOUT, fresh.index[-1]))
        assert HOLDOUT < fresh.index[-1] <= END
        # Terminal bar supplies only its opening mark, including when the bar is still trading.
        fresh.iloc[-1, fresh.columns.get_loc("close")] = fresh.open.iloc[-1]
        fresh.to_csv(SNAPSHOT)
    prices = pd.concat([load_prices(HISTORY), load_prices(SNAPSHOT)])
    end = prices.index[-1]
    base = forecasts(prices, HOLDOUT, end)
    summary, daily = backtest(base, rule["selected_band"])
    summary.to_csv(ROOT / "holdout_results.csv", index_label="strategy")
    daily.to_csv(ROOT / "holdout_daily.csv", index_label="date")
    np.testing.assert_allclose(1 + summary.at["hold", "total"],
                               prices.open.loc[end] / prices.open.loc[HOLDOUT] * (1 - COST) ** 2)
    print(f"{len(daily)} daily returns from {HOLDOUT.date()} open to {end.date()} open")
    print(summary.to_string())


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("stage", choices=["freeze", "evaluate"])
    parser.add_argument("--prior-ledger", type=Path)
    arguments = parser.parse_args()
    if arguments.stage == "freeze":
        freeze(arguments.prior_ledger)
    else:
        evaluate()
