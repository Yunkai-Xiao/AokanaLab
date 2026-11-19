"""Monthly factor portfolios and walk-forward SPX short-volatility research.

Run after backtest.py (uses its prices.csv). Dependencies: numpy, pandas, requests.
"""
from io import StringIO
from pathlib import Path
from zipfile import ZipFile
import re

import numpy as np
import pandas as pd
import requests
from backtest import prices as download_prices

HERE = Path(__file__).resolve().parent
OUT = HERE / "quant_results"
OUT.mkdir(exist_ok=True)
FRENCH = "https://mba.tuck.dartmouth.edu/pages/faculty/ken.french/ftp/"


def download(url):
    path = OUT / url.rsplit("/", 1)[1]
    if not path.exists():
        r = requests.get(url, timeout=45)
        r.raise_for_status()
        path.write_bytes(r.content)
    return path


def french_monthly(name):
    with ZipFile(download(FRENCH + name + "_CSV.zip")) as archive:
        lines = archive.read(archive.namelist()[0]).decode("latin1").replace("\r", "").splitlines()
    start = next(i for i, line in enumerate(lines) if line.startswith(","))
    end = start + 1
    while end < len(lines) and re.match(r"^\d{6},", lines[end]):
        end += 1
    table = pd.read_csv(StringIO("\n".join(lines[start:end])), index_col=0)
    table.index = pd.PeriodIndex(table.index.astype(str), freq="M")
    return table.replace([-99.99, -999], np.nan).div(100)


def metrics(returns, rf):
    assert returns.notna().all() and len(returns) > 12
    wealth = (1 + returns).cumprod()
    excess = returns - rf.loc[returns.index]
    return {"CAGR": wealth.iloc[-1] ** (12 / len(wealth)) - 1,
            "monthly_max_drawdown": (wealth / wealth.cummax().clip(lower=1) - 1).min(),
            "sharpe": excess.mean() / excess.std() * np.sqrt(12)}


def monthly_compound(returns):
    return (1 + returns).groupby(returns.index.to_period("M")).prod() - 1


def etf_proxy():
    cache = OUT / "etf_month_ends.csv"
    if cache.exists():
        levels = pd.read_csv(cache, index_col=0)
        levels.index = pd.PeriodIndex(levels.index, freq="M")
    else:
        series = [download_prices(symbol) for symbol in ("MTUM", "QUAL")]
        daily = pd.concat(series, axis=1).loc["2017-12":"2025-12"]
        assert daily.notna().all().all()
        levels = daily.groupby(daily.index.to_period("M")).last()
        levels.to_csv(cache)
    assert list(levels.index) == list(pd.period_range("2017-12", "2025-12", freq="M"))
    growth = levels.div(levels.shift()).iloc[1:]
    gross = growth.mean(axis=1)
    drift = (.5 * growth.MTUM / gross - .5).abs()
    net = gross * (1 - 2 * .0005 * drift) - 1
    net.iloc[0] = (1 + net.iloc[0]) * .9995 - 1
    return net


def option_schedule(prices):
    vix_path = download("https://cdn.cboe.com/api/global/us_indices/daily_prices/VIX_History.csv")
    vix = pd.read_csv(vix_path, parse_dates=["DATE"]).set_index("DATE").CLOSE
    daily_var = np.log(prices.SPY).diff().pow(2) * 252
    features = pd.DataFrame({n: np.log(daily_var.rolling(n).mean()) for n in (5, 22, 66)})
    target = np.log(daily_var.rolling(21).mean().shift(-21))
    records = []
    for month, group in prices.loc["2007-12":"2025-12"].groupby(prices.loc["2007-12":"2025-12"].index.to_period("M")):
        third_friday = month.start_time + pd.offsets.WeekOfMonth(week=2, weekday=4)
        execution = group.index[group.index <= third_friday][-1]
        i = prices.index.get_loc(execution) - 1
        signal_day = prices.index[i]
        # At i only labels starting at or before i-21 have fully matured.
        history = features.join(target.rename("target")).iloc[:i-20].dropna().tail(756)
        assert len(history) >= 252 and prices.index.get_loc(history.index[-1]) + 21 <= i
        x = np.column_stack([np.ones(len(history)), history[features.columns]])
        y = history.target.to_numpy()
        beta = np.linalg.lstsq(x, y, rcond=None)[0]
        fitted = np.r_[1, features.loc[signal_day]] @ beta
        forecast = np.exp(fitted) * np.exp(y - x @ beta).mean()
        implied = (vix.at[signal_day] / 100) ** 2
        records.append((execution, signal_day, history.index[-1], implied, forecast, int(implied > 1.25 * forecast)))
    return pd.DataFrame(records, columns=["execution", "signal_day", "last_training_feature_date",
                                          "implied_variance", "forecast_variance", "sell"]).set_index("execution")


def option_book(prices, schedule, allocations, round_trip):
    # Trade PUT-index exposure at the roll-day close. Underlying index is a proxy,
    # not a fill. Fee is prepaid per new monthly position as a share of capital.
    rets = prices[["PUT", "BIL"]].pct_change(fill_method=None)
    weight, result = 0., {}
    for day, r in rets.loc[schedule.index[0]:"2025-12"].iterrows():
        risky = weight * (1 + r.PUT)
        gross = risky + (1 - weight) * (1 + r.BIL)
        weight = risky / gross
        if day in allocations.index:
            weight = allocations.at[day]
            gross *= 1 - round_trip * weight
        result[day] = gross - 1
    return pd.Series(result)


def paired_interval(a, b):
    # Paired circular 12-month blocks; intervals conditional on this historical sample.
    assert a.index.equals(b.index)
    rng = np.random.default_rng(433)
    n = len(a)
    starts = rng.integers(n, size=(5000, (n + 11) // 12))
    draws = ((starts[:, :, None] + np.arange(12)) % n).reshape(5000, -1)[:, :n]
    def growth(x):
        return np.expm1(12 * np.log1p(x.to_numpy())[draws].mean(axis=1))
    return np.quantile(growth(a) - growth(b), [.025, .975])


def main():
    prices = pd.read_csv(HERE / "prices.csv", parse_dates=["date"]).set_index("date")
    prices = prices.loc[prices.SPY.notna(), ["SPY", "PUT", "BIL"]]
    assert prices.loc["2007-12":"2025"].notna().all().all()
    mom = french_monthly("25_Portfolios_ME_Prior_12_2")["BIG HiPRIOR"]
    op = french_monthly("25_Portfolios_ME_OP_5x5")["BIG HiOP"]
    factors = french_monthly("F-F_Research_Data_5_Factors_2x3")
    factors = factors.join(french_monthly("F-F_Momentum_Factor"))
    equity_gross = (mom + op) / 2
    schedule = option_schedule(prices)
    schedule.to_csv(OUT / "roll_signals.csv")
    # Set static comparator using only 2008-17 decisions and freeze for 2018+.
    static_weight = schedule.loc["2008":"2017", "sell"].mean()
    fixed = pd.Series(static_weight, index=schedule.index)
    monthly = pd.DataFrame({"SPY": monthly_compound(prices.SPY.pct_change(fill_method=None)),
                            "factor": (1 + equity_gross) * .9995 - 1,
                            "factor_double_cost": (1 + equity_gross) * .999 - 1,
                            "large_momentum_gross": mom, "large_profitability_gross": op,
                            "US_market": factors["Mkt-RF"] + factors.RF})
    daily = {}
    for name, weights, cost in [("timed_put", schedule.sell, .001),
                                ("static_put_mix", fixed, .001),
                                ("always_put", fixed * 0 + 1, .001),
                                ("timed_put_double_cost", schedule.sell, .002)]:
        daily[name] = option_book(prices, schedule, weights, cost)
        monthly[name] = monthly_compound(daily[name])
    periods = {"early": ("2008-01", "2017-12"), "late": ("2018-01", "2025-12")}
    rows = []
    for label, (start, end) in periods.items():
        block = monthly.loc[start:end]
        assert len(block) == (120 if label == "early" else 96)
        for name, ret in block.items():
            rows.append({"period": label, "strategy": name, **metrics(ret, factors.RF)})
    proxy = etf_proxy()
    monthly["MTUM_QUAL"] = proxy
    rows.append({"period": "late", "strategy": "MTUM_QUAL", **metrics(proxy, factors.RF)})
    summary = pd.DataFrame(rows).set_index(["period", "strategy"])
    monthly.loc["2008":"2025"].to_csv(OUT / "monthly_returns.csv")
    summary.to_csv(OUT / "metrics.csv")
    print(summary.round(4))
    print("Static PUT weight:", static_weight, "late trades:", schedule.loc["2018":"2025","sell"].sum())
    late = monthly.loc["2018":"2025"]
    for a, b in [("factor", "SPY"), ("timed_put", "static_put_mix")]:
        print(a, "minus", b, "95% interval:", paired_interval(late[a], late[b]))
    for name, ret in daily.items():
        wealth = (1 + ret.loc["2018":"2025"]).cumprod()
        print(name, "late daily drawdown", (wealth / wealth.cummax().clip(lower=1) - 1).min())
    # Test whether return survives adjustment for the market and five known styles.
    for start, end in [("1964","2017"), ("2018","2025")]:
        f = factors.loc[start:end]
        x = np.column_stack([np.ones(len(f)), f[["Mkt-RF","SMB","HML","RMW","CMA","Mom"]]])
        r = (1 + equity_gross.loc[f.index]) * .9995 - 1
        coeff = np.linalg.lstsq(x, r - f.RF, rcond=None)[0]
        print(start, end, "factor CAGR / US market CAGR / six-factor arithmetic alpha:",
              metrics(r, f.RF)["CAGR"], metrics(f["Mkt-RF"] + f.RF, f.RF)["CAGR"], 12 * coeff[0])


if __name__ == "__main__":
    main()
