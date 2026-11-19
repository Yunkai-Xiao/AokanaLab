"""Compare US equity and SPX option strategies. Run with pandas, matplotlib and requests."""
from concurrent.futures import ThreadPoolExecutor
from io import BytesIO
from pathlib import Path

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.ticker import PercentFormatter
import pandas as pd
import requests

HERE = Path(__file__).resolve().parent
START, END = "2007-12-31", "2026-10-30"
COST = 0.0005  # Per dollar traded, on each ETF leg.


def prices(symbol):
    headers = {"User-Agent": "Mozilla/5.0"}
    if symbol in ("SPY", "BIL", "MTUM", "QUAL"):
        url = f"https://query1.finance.yahoo.com/v8/finance/chart/{symbol}"
        params = dict(period1=1136073600, period2=1793491200, interval="1d")
        response = requests.get(url, params=params, headers=headers, timeout=45)
        response.raise_for_status()
        chart = response.json()["chart"]["result"][0]
        dates = pd.to_datetime(chart["timestamp"], unit="s", utc=True)
        dates = dates.tz_convert("America/New_York").tz_localize(None).normalize()
        values = pd.Series(chart["indicators"]["adjclose"][0]["adjclose"], index=dates)
    else:
        url = f"https://cdn.cboe.com/api/global/us_indices/daily_prices/{symbol}_History.csv"
        response = requests.get(url, headers=headers, timeout=45)
        response.raise_for_status()
        values = pd.read_csv(BytesIO(response.content), parse_dates=["DATE"]).set_index("DATE")[symbol]
    assert values.index.is_unique
    return values.sort_index().rename(symbol)


def portfolio(assets, targets, initial, cost=COST):
    # The prior close's holdings earn today's return before a closing rebalance.
    weights = initial
    value = 1 - cost
    path = [value]
    changes = 0
    for day, row in assets.pct_change().iloc[1:].iterrows():
        stock = weights * (1 + row.SPY)
        bills = (1 - weights) * (1 + row.BIL)
        value *= stock + bills
        weights = stock / (stock + bills)
        if day in targets.index:
            target = targets.at[day]
            turnover = abs(weights - target)
            value *= 1 - 2 * cost * turnover
            changes += turnover > 0.5
            weights = target
        path.append(value)
    return pd.Series(path, index=assets.index), changes


def main():
    cache = HERE / "prices.csv"
    if cache.exists():
        data = pd.read_csv(cache, index_col=0, parse_dates=True)
    else:
        with ThreadPoolExecutor(max_workers=4) as pool:
            data = pd.concat(list(pool.map(prices, ["SPY", "BIL", "BXM", "PUT"])), axis=1)
        data = data.loc["2006":END]
        data.to_csv(cache, index_label="date")
    spy = data.SPY.dropna()
    assets = data[["SPY", "BIL"]].reindex(spy.loc[START:END].index)
    assert assets.notna().all().all() and (assets > 0).all().all()
    assert assets.index[0] == pd.Timestamp(START) and assets.index[-1] == pd.Timestamp(END)
    month_ends = spy.groupby(spy.index.to_period("M")).tail(1)
    nav = pd.DataFrame(index=assets.index)
    nav["SPY"] = (1 - COST) * assets.SPY / assets.SPY.iloc[0]
    balanced = pd.Series(.60, index=month_ends.index)
    nav["60% SPY / 40% BIL"], _ = portfolio(assets, balanced, .60)
    for months in (8, 10, 12):
        signals = (month_ends > month_ends.rolling(months).mean()).astype(float)
        # Decide after month-end, trade at the following trading day's close.
        targets = signals.reindex(spy.index).shift(1).dropna()
        trend, changes = portfolio(assets, targets, targets.loc[:START].iloc[-1])
        if months == 10:
            nav["10-month trend"] = trend
        print(f"{months} months: terminal {trend.iloc[-1]:.3f}, drawdown {(trend/trend.cummax()-1).min():.2%}, switches {changes}")
    for symbol in ("BXM", "PUT"):
        levels = data[symbol].reindex(nav.index)
        assert levels.loc[[START, END]].notna().all()
        print(symbol, "missing observations:", levels.index[levels.isna()].strftime("%Y-%m-%d").tolist())
        nav[symbol] = levels / levels.iloc[0]

    # Capital immediately before initialization was 1. Use it as the baseline.
    elapsed = (nav.index[-1] - nav.index[0]).days / 365.2425
    drawdown = nav / nav.cummax().clip(lower=1) - 1
    monthly = nav.groupby(nav.index.to_period("M")).last()
    monthly.iloc[0] = 1
    yearly = monthly.groupby(monthly.index.year).last().pct_change().dropna()
    rolling = monthly.pct_change(60).dropna()
    summary = pd.DataFrame({"CAGR": nav.iloc[-1] ** (1/elapsed) - 1,
                            "vol_monthly_annualized": monthly.pct_change().std() * 12**.5,
                            "max_drawdown": drawdown.min(), "ending_USD": nav.iloc[-1] * 10000,
                            "worst_full_year": yearly.iloc[:-1].min(),
                            "5y_windows_beating_SPY": rolling.gt(rolling.SPY, axis=0).sum()})
    print(summary.to_string(), "\n", yearly.round(4).to_string(), "\n5y windows:", len(rolling))
    print("Worst drawdown dates:", drawdown.idxmin().to_dict())
    summary.to_csv(HERE / "summary.csv", index_label="strategy")
    yearly.to_csv(HERE / "calendar_returns.csv", index_label="year_2026_is_YTD")
    fig, axes = plt.subplots(2, 1, figsize=(10, 7), sharex=True, height_ratios=[1.65, 1], layout="constrained")
    for col, color in zip(nav, ["#182e50", "#24936b", "#006cb6", "#b66b16", "#994e83"]):
        axes[0].plot(nav[col].dropna() * 10000, label=col, color=color, linewidth=1.35)
        axes[1].plot(drawdown[col].dropna(), color=color, linewidth=1)
    axes[0].set(title="Growth of $10,000  |  Dec 2007 – Oct 2026", ylabel="USD (log scale)", yscale="log")
    axes[0].legend(ncol=3, fontsize=9)
    axes[1].set(ylabel="Drawdown from peak")
    axes[1].yaxis.set_major_formatter(PercentFormatter(1))
    for ax in axes:
        ax.grid(alpha=.2)
    fig.savefig(HERE / "performance.png", dpi=155)


if __name__ == "__main__":
    main()
