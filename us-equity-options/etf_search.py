"""Implement the three ETF families in search_design.md."""
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

import numpy as np
import pandas as pd
import requests

OUT = Path(__file__).resolve().parent / "search_results"
OUT.mkdir(exist_ok=True)
SECTORS = "XLB XLE XLF XLI XLK XLP XLU XLV XLY".split()
ASSETS = ["QQQ", "IEF", "GLD"]
SYMBOLS = SECTORS + ASSETS + ["QLD", "BIL", "SPY"]
SPLITS = {"early": ("2008","2017"), "validation": ("2018","2022"), "late": ("2023","2026-10")}


def download(symbol):
    url = f"https://query1.finance.yahoo.com/v8/finance/chart/{symbol}"
    r = requests.get(url, params=dict(period1=1104537600, period2=1793491200, interval="1d"),
                     headers={"User-Agent": "Mozilla/5.0"}, timeout=40)
    r.raise_for_status()
    c = r.json()["chart"]["result"][0]
    dates = pd.to_datetime(c["timestamp"], utc=True, unit="s").tz_convert("America/New_York").tz_localize(None).normalize()
    return pd.Series(c["indicators"]["adjclose"][0]["adjclose"], index=dates, name=symbol)


def get_data():
    path = OUT / "adjusted_etfs.csv"
    if not path.exists():
        with ThreadPoolExecutor(max_workers=5) as pool:
            pd.concat(list(pool.map(download, SYMBOLS)), axis=1).sort_index().to_csv(path)
    p = pd.read_csv(path, index_col=0, parse_dates=True).loc[:"2026-10-30"]
    assert p.index.is_unique and p.loc["2007-12":].notna().all().all() and p.index[-1] == pd.Timestamp("2026-10-30")
    return p


def schedules(p):
    r = p.pct_change(fill_method=None)
    monthly = p.groupby(p.index.to_period("M")).tail(1).index
    weekly = p.groupby(p.index.to_period("W-FRI")).tail(1).index
    scores = sum(np.log(p[SECTORS].shift(5) / p[SECTORS].shift(n)) for n in (126, 252)) / 2
    vols = r[SECTORS].rolling(63).std()
    breadth = (p[SECTORS] > p[SECTORS].rolling(200).mean()).mean(axis=1)
    mom = (1 / vols).where(scores.rank(axis=1, ascending=False, method="first") <= 3, 0)
    mom = mom.div(mom.sum(axis=1), axis=0).mul(breadth, axis=0)
    mom["BIL"] = 1 - breadth
    reversal = p[SECTORS].pct_change(5, fill_method=None).sub(p.SPY.pct_change(5), axis=0)
    reversal = (reversal.rank(axis=1, method="first") <= 3).astype(float) / 3
    targets = {"sector_momentum": mom.loc[monthly], "sector_reversal": reversal.loc[weekly],
               "equal_sectors": pd.DataFrame(1/9, index=monthly, columns=SECTORS),
               "equal_assets": pd.DataFrame(1/3, index=weekly, columns=ASSETS)}
    for name in ["risk_budget", "vol_scaled_equal"]:
        rows = {}
        for day in weekly[weekly >= "2007-10-01"]:
            cov = r.loc[:day, ASSETS].tail(63).cov().to_numpy() * 252
            w = 1 / np.sqrt(cov.diagonal()) if name == "risk_budget" else np.ones(3)
            w /= w.sum()
            scale = min(.12 / np.sqrt(w @ cov @ w), 2., 1 / (1 - w[0]/2))
            extra = max(scale - 1., 0.)
            rows[day] = [max(0., w[0]*scale - 2*extra), w[1]*scale, w[2]*scale,
                         extra, max(0., 1-scale)]
        targets[name] = pd.DataFrame.from_dict(rows, orient="index", columns=ASSETS+["QLD","BIL"])
    return targets


def path(p, target, fee):
    target = target.reindex(columns=p.columns, fill_value=0).loc["2007-10":]
    assert np.allclose(target.sum(axis=1), 1) and target.min().min() >= -1e-12
    orders = target.reindex(p.index).shift(1)
    first = orders.loc[:"2007-12-31"].dropna().iloc[-1]
    weights = first.to_numpy()
    rr = p.pct_change(fill_method=None).loc["2008":]
    output = []
    for i,(row, order) in enumerate(zip(rr.to_numpy(), orders.loc[rr.index].to_numpy())):
        pos = weights * (1 + row)
        gross = pos.sum()
        weights = pos / gross
        turnover = float(i == 0)
        if np.isfinite(order[0]):
            turnover += abs(weights - order).sum()
            weights = order
        output.append(gross * (1 - fee * turnover) - 1)
    return pd.Series(output, index=rr.index)


def stats(r, cash):
    wealth = (1 + r).cumprod()
    xs = r - cash.loc[r.index]
    return {"CAGR": wealth.iloc[-1]**(252/len(r)) - 1,
            "DD": (wealth/wealth.cummax().clip(lower=1)-1).min(),
            "sharpe": xs.mean()/xs.std()*np.sqrt(252) if xs.std() else np.nan}


def main():
    p = get_data()
    targets = schedules(p)
    cash = p.BIL.pct_change()
    rows = []
    for fee in [.0005,.001]:
        daily = pd.DataFrame({k:path(p,v,fee) for k,v in targets.items()})
        for sym in ["SPY","QQQ","BIL"]:
            daily[sym] = p[sym].pct_change()
        for period,(start,end) in SPLITS.items():
            for name, r in daily.loc[start:end].items():
                rows.append(dict(cost=fee,period=period,strategy=name,**stats(r,cash)))
        daily.to_csv(OUT / f"etf_daily_{int(10000*fee)}bp.csv")
    report = pd.DataFrame(rows).set_index(["cost","period","strategy"])
    report.to_csv(OUT / "etf_summary.csv")
    print(report.loc[.001].round(3))


if __name__ == "__main__":
    main()
