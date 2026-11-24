"""Reproduce with Python, pandas, numpy, requests, duckdb, exchange_calendars and yfinance."""
from pathlib import Path
import os
import tempfile

import duckdb
import exchange_calendars as xcals
import numpy as np
import pandas as pd
import requests
import yfinance as yf

OUT = Path(__file__).resolve().parent
CACHE = Path(os.environ.get("LEAPS_BARS_CACHE", Path(tempfile.gettempdir()) / "historical_leaps_bars_nov23"))
SYMBOLS = ["AAPL", "MSFT", "INTC", "CSCO"]
SOURCE = "https://huggingface.co/datasets/syncster-data/historical-market-data/resolve/main/data"
BUCKETS = [(1.5, 2.5), (3.5, 4.5), (5.5, 6.5), (7.5, 8.5), (2, float("inf")), (4, float("inf")), (6, float("inf")), (8, float("inf"))]
FEE = 0.65 / 100
SLIPPAGE = (0, 0.01, 0.03, 0.05)


def cached(name, location):
    path = CACHE / name
    if not path.exists():
        with requests.get(f"{SOURCE}/{location}", stream=True, timeout=(15, 90)) as response:
            response.raise_for_status()
            partial = path.with_suffix(".part")
            with partial.open("wb") as handle:
                for block in response.iter_content(1024 * 1024):
                    handle.write(block)
            partial.replace(path)
    return str(path)


def history(symbol):
    path = CACHE / f"{symbol}_yf_daily.csv"
    if not path.exists():
        try:
            data = yf.Ticker(symbol).history(start="2021-12-30", end="2026-10-27", auto_adjust=False, raise_errors=True)
            data.index = data.index.tz_localize(None)
            assert len(data) > 1150
            data.to_csv(path)
        except Exception as exc:
            raise RuntimeError(f"Daily data unavailable for {symbol}") from exc
    return pd.read_csv(path, index_col=0, parse_dates=True)


def first_index_at_or_after(index, time):
    return int(index.searchsorted(time))


def run_symbol(symbol, con, calendar):
    daily = history(symbol)
    daily["decline"] = -100 * daily["Adj Close"].pct_change()
    options_paths = []
    for year in range(2023, 2027):
        old = Path(tempfile.gettempdir()) / "msft_exp24_probe.parquet"
        if symbol == "MSFT" and year == 2024 and old.exists():
            options_paths.append(str(old))
        else:
            options_paths.append(cached(f"{symbol}_{year}.parquet", f"options/1m/{symbol}/{year}.parquet"))
    stock_file = cached(f"{symbol}_stock.parquet", f"stocks/1m/{symbol[0]}/{symbol}.parquet")
    # All timestamps used below are exchange-local, and include early-close handling.
    session_join = "join calendar c on ts::date=c.day and ts::timestamp>=c.start_time and ts::timestamp<c.end_time"
    observed = con.execute(f"""
        select distinct ts::date as day, expiry,strike from read_parquet(?) {session_join}
        where "right"='C' and open>0 and volume>0 and ts::date between '2022-01-01' and '2024-12-31'
        and date_diff('day', ts::date, expiry) between 455 and 647
    """, [options_paths]).df()
    by_day = dict(tuple(observed.groupby("day")))
    signals = daily.loc["2022":"2024"]
    rows = []
    for date, row in signals[signals.decline >= 1.5].iterrows():
        i = daily.index.get_loc(date)
        entry = daily.index[i + 1]
        item = dict(symbol=symbol, signal=date, decline=row.decline, target=round(daily.Close.iat[i - 1], 2),
                    entry_day=entry, status="no_contract")
        rows.append(item)
        if date not in by_day:
            continue
        choices = by_day[date].assign(term=lambda x: (x.expiry-entry).dt.days,
                                      distance=lambda x: (x.strike / row.Close-1).abs())
        choices = choices[choices.term.between(455,640) & (choices.distance <= 0.05)].copy()
        if choices.empty:
            continue
        choices["term_error"] = (choices.term-548).abs()
        selected = choices.sort_values(["term_error","distance","strike","expiry"]).iloc[0]
        item.update(expiry=selected.expiry, strike=selected.strike, status="no_entry_print")
    selected_keys = pd.DataFrame(rows)[["expiry","strike"]].dropna().drop_duplicates()
    con.register("selected_keys",selected_keys)
    tape = con.execute(f"""
        select ts::timestamp as stamp, q.expiry,q.strike,q.open as price
        from read_parquet(?) q join selected_keys k on k.expiry=q.expiry and k.strike=q.strike
        {session_join} where q."right"='C' and q.volume>0 and q.open>0 order by stamp
    """,[options_paths]).df()
    assert not tape.duplicated(["stamp","expiry","strike"]).any()
    contracts = {key:frame.set_index("stamp").price for key,frame in tape.groupby(["expiry","strike"])}
    stock = con.execute(f"""select ts::timestamp as stamp, high from read_parquet(?) {session_join}
        where ts::date >= '2022-01-01' and volume>0 order by stamp""",[stock_file]).df().set_index("stamp").high
    assert stock.index.is_unique
    last_stock_day = stock.index[-1].normalize()
    highs_by_day = stock.groupby(stock.index.normalize()).max()
    for item in rows:
        if "expiry" not in item:
            continue
        expiry, strike, entry = item["expiry"], item["strike"], item["entry_day"]
        assert expiry <= last_stock_day and expiry in daily.index
        prices = contracts[(expiry,strike)]
        start = first_index_at_or_after(prices.index, entry)
        if start == len(prices) or prices.index[start].normalize() != entry:
            continue
        buy_time, buy = prices.index[start], prices.iloc[start]
        target = item["target"]
        # Use cents for daily quotes and require agreement on a touch from both tapes.
        stock_days = daily.loc[entry:expiry]
        assert stock_days.index.isin(highs_by_day.index).all()
        candidate_days = stock_days.index[(stock_days.High.round(2) >= target) &
                                          (highs_by_day.reindex(stock_days.index).round(4) >= target)]
        touch = pd.NaT
        if len(candidate_days):
            first = candidate_days[0]
            hits = stock.loc[first:first+pd.Timedelta(hours=16)].round(4) >= target
            touch = hits.index[hits][0]
        if pd.notna(touch) and touch <= buy_time:
            item.update(status="target_before_entry_or_same_minute",touch=touch)
            continue
        closing = calendar.loc[expiry,"end_time"]
        intrinsic = max(daily.at[expiry,"Close"]-strike, 0)
        exit_time, sell, route = closing, intrinsic, "expiry_no_touch"
        if pd.notna(touch):
            j = first_index_at_or_after(prices.index, touch+pd.Timedelta(minutes=1))
            if j < len(prices) and prices.index[j] < closing:
                exit_time, sell, route = prices.index[j], prices.iloc[j], "sell_after_touch"
            else:
                route = "expiry_no_exit_print"
        item.update(status="entered",buy_time=buy_time,buy_print=buy,touch=touch,exit_time=exit_time,
                    exit_value=sell,route=route,expiry_intrinsic=intrinsic,days=(exit_time.date()-buy_time.date()).days)
        for cost in SLIPPAGE:
            debit = buy*(1+cost)+FEE
            credit = max(0, sell*(1-cost)-FEE) if route=="sell_after_touch" else sell
            item[f"net_{int(round(100*cost))}pct"] = credit/debit-1
        assert exit_time>buy_time and (pd.isna(touch) or touch>buy_time)
    return pd.DataFrame(rows)


def summary(df):
    reports=[]
    for lower, upper in BUCKETS:
        b=df[(df.decline>=lower)&(df.decline<upper)]
        g=b[b.status=="entered"].sort_values(["buy_time","symbol"])
        if g.empty:
            continue
        free={}
        serial=[]
        for ix,t in g.iterrows():
            if t.buy_time>free.get(t.symbol,pd.Timestamp.min):
                serial.append(ix)
                free[t.symbol]=t.exit_time
        for cost in SLIPPAGE:
            col=f"net_{int(round(100*cost))}pct"
            r=g[col]
            reports.append(dict(drop_low=lower,drop_high=upper,per_side_cost=cost,signals=len(b),
                missing_contract=(b.status=="no_contract").sum(),missing_entry=(b.status=="no_entry_print").sum(),
                already_rebounded=(b.status=="target_before_entry_or_same_minute").sum(),trades=len(r),
                hits=g.touch.notna().sum(),wins=(r>0).sum(),win_rate=(r>0).mean(),mean_net=r.mean(),
                median_net=r.median(),avg_win=r[r>0].mean(),avg_loss=r[r<=0].mean(),worst=r.min(),
                median_days=g.days.median(),mean_days=g.days.mean(),serial_n=len(serial),
                serial_win=(g.loc[serial,col]>0).mean(),serial_mean=g.loc[serial,col].mean()))
    return pd.DataFrame(reports)


if __name__=="__main__":
    CACHE.mkdir(exist_ok=True,parents=True)
    cal=xcals.get_calendar("XNYS").schedule.loc["2021-12":"2026-10",["open","close"]].copy()
    cal.index=pd.DatetimeIndex(cal.index).tz_localize(None)
    for col in cal:
        cal[col]=cal[col].dt.tz_convert("America/New_York").dt.tz_localize(None)
    cal=cal.rename(columns=dict(open="start_time",close="end_time")).rename_axis("day")
    con=duckdb.connect(config={"threads":4})
    con.execute("set timezone='America/New_York'")
    con.register("calendar",cal.reset_index())
    ledger=pd.concat([run_symbol(s,con,cal) for s in SYMBOLS],ignore_index=True)
    assert not ledger.duplicated(["symbol","signal"]).any()
    report=summary(ledger)
    assert (report.trades+report.missing_contract+report.missing_entry+report.already_rebounded==report.signals).all()
    ledger.to_csv(OUT/"events.csv",index=False)
    report.to_csv(OUT/"results.csv",index=False)
    print(report[report.per_side_cost==.03].round(4).to_string(index=False))


