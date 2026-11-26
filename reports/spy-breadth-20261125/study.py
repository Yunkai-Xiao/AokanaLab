from pathlib import Path
import subprocess
import sys
from io import BytesIO, StringIO

import numpy as np
import pandas as pd
import requests

ROOT = Path(__file__).resolve().parent
LAST = "2026-11-24"
BREADTH = "https://tradermonty.github.io/market-breadth-analysis/market_breadth_data.csv"
UPTREND = "https://raw.githubusercontent.com/tradermonty/uptrend-dashboard/main/data/uptrend_ratio_timeseries.csv"
SPY = "https://query1.finance.yahoo.com/v8/finance/chart/SPY"
HORIZONS = (21, 63, 126, 252)


def download(url, **kwargs):
    response = requests.get(url, timeout=45, headers={"User-Agent": "Mozilla/5.0"}, **kwargs)
    response.raise_for_status()
    return response


def snapshot():
    folder = ROOT / "inputs"
    folder.mkdir(exist_ok=True)
    if not (folder / "spy.csv.gz").exists():
        data = download(SPY, params={"period1": 725846400, "period2": int(pd.Timestamp("2026-11-25", tz="UTC").timestamp()), "interval": "1d"}).json()["chart"]["result"][0]
        dates = pd.to_datetime(data["timestamp"], unit="s", utc=True).tz_convert("America/New_York")
        spy = pd.DataFrame({"date": dates.strftime("%Y-%m-%d"), "close": data["indicators"]["quote"][0]["close"]})
        spy = spy[spy.date <= LAST]
        assert spy.date.iloc[0] == "1993-01-29" and spy.date.iloc[-1] == LAST
        assert spy.close.notna().all() and spy.close.gt(0).all()
        spy.to_csv(folder / "spy.csv.gz", index=False)
    for name, url, date in [("breadth", BREADTH, "Date"), ("uptrend", UPTREND, "date")]:
        path = folder / (name + ".csv.gz")
        if not path.exists():
            table = pd.read_csv(BytesIO(download(url).content))
            if name == "uptrend":
                table = table[table.worksheet.eq("all") | table.worksheet.str.startswith("sec_")]
            table = table[table[date] <= LAST]
            assert table[date].max() == LAST
            table.to_csv(path, index=False)
    return pd.read_csv(folder / "spy.csv.gz", index_col="date").close


def events(prices, threshold):
    high = -np.inf
    armed = True
    for i, close in enumerate(prices):
        if close >= high:
            high, armed = close, True
        elif armed and close / high - 1 <= -threshold:
            yield i, high
            armed = False


def build_table(spy):
    assert spy.index.is_unique and spy.index.is_monotonic_increasing
    rows = []
    for threshold in (0.08, 0.10):
        for i, high in events(spy, threshold):
            row = {"threshold": threshold, "date": spy.index[i], "close": spy.iloc[i], "peak": high,
                   "drawdown": spy.iloc[i] / high - 1, "signal_date": spy.index[i-1],
                   "comparison_date": spy.index[i-6], "earlier_signal_date": spy.index[i-2]}
            for n in HORIZONS:
                if i+n < len(spy):
                    row[f"ret{n}"] = spy.iloc[i+n] / spy.iloc[i] - 1
                    path = spy.iloc[i:i+n+1]
                    row[f"worst_from_entry{n}"] = path.min() / path.iloc[0] - 1
                    row[f"max_drawdown{n}"] = (path / path.cummax() - 1).min()
            rows.append(row)
    return pd.DataFrame(rows)


def main():
    spy = snapshot()
    table = build_table(spy)
    dates = sorted(set(table.signal_date) | set(table.comparison_date) | set(table.earlier_signal_date) | {LAST})
    for skill in ("breadth", "uptrend"):
        raw = subprocess.check_output([sys.executable, str(ROOT / "score.py"), skill, *dates], text=True)
        scores = pd.read_csv(StringIO(raw), index_col="requested")
        for col in ["score", "level", "asof"]:
            table[f"{skill}_{col}"] = table.signal_date.map(scores[col])
        for col in ["score", "level"]:
            table[f"{skill}_{col}_change5"] = table[f"{skill}_{col}"] - table.comparison_date.map(scores[col])
        table[f"{skill}_score_lag2"] = table.earlier_signal_date.map(scores.score)
        print(skill, "validation snapshot", scores.loc[LAST].to_dict())
    table.to_csv(ROOT / "events.csv", index=False, float_format="%.8f")
    print(table.loc[table.breadth_score.notna(),["threshold","date","breadth_score","breadth_score_change5","uptrend_score","uptrend_score_change5","ret63","worst_from_entry63"]].to_string(index=False))


if __name__ == "__main__":
    main()
