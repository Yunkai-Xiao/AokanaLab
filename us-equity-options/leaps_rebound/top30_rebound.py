"""US top 30 equity rebound study. Universe frozen at the 2022-01-07 snapshot."""
from concurrent.futures import ThreadPoolExecutor
from math import floor


import duckdb
import exchange_calendars as xcals
import numpy as np
import pandas as pd
import requests
from bs4 import BeautifulSoup
import yfinance as yf

from rebound import CACHE, OUT, cached
from stock_rebound import STOP, summarize, cash_return

RANK_URL = "https://www.value.today/rankings/top-100/2022-01-07"
SYMBOLS = "AAPL MSFT GOOGL AMZN TSLA META BRK-B NVDA JPM V JNJ UNH HD BAC WMT PG MA PFE XOM DIS KO CSCO AVGO NKE LLY ADBE CVX PEP ABT NFLX".split()
GLOBAL_RANKS = [1,2,4,5,6,7,8,9,12,13,14,16,17,19,20,21,24,27,29,30,32,33,34,38,39,40,41,42,43,44]
RESULT = OUT / "top30"
RESULT.mkdir(exist_ok=True)


def minute_paths(symbol):
    names = {"BRK-B":["BRK.B"], "META":["META"]}.get(symbol,[symbol])
    return [cached(f"{s}_stock.parquet", f"stocks/1m/{s[0]}/{s}.parquet") for s in names]


def prepare():
    response = requests.get(RANK_URL, timeout=25)
    response.raise_for_status()
    records = []
    for tr in BeautifulSoup(response.content,"html.parser").select("tr"):
        cells = [td.get_text(" ",strip=True) for td in tr.select("td")]
        if len(cells)>=4 and "USA" in cells[2]:
            records.append((int(cells[0]),cells[1],cells[3]))
    ranks = pd.DataFrame(records[:30],columns=["global_rank","issuer","market_cap_snapshot"])
    assert ranks.global_rank.tolist()==GLOBAL_RANKS
    ranks.insert(0,"symbol",SYMBOLS)
    ranks.to_csv(RESULT/"universe.csv",index=False)
    missing = [s for s in SYMBOLS if not (CACHE/f"top30_{s}_daily.csv").exists()]
    if missing:
        try:
            price = yf.download(missing,start="2021-12-30",end="2026-10-24",auto_adjust=False,
                                actions=True,threads=4,progress=False,timeout=20)
            for s in missing:
                f=price.xs(s,axis=1,level=1).dropna(subset=["Open","Close"])
                assert len(f)==1209 and f.index[-1]==STOP, (s,len(f))
                f.to_csv(CACHE/f"top30_{s}_daily.csv")
        except Exception as exc:
            raise RuntimeError("Daily prices or corporate actions incomplete") from exc
    with ThreadPoolExecutor(max_workers=5) as pool:
        for s,paths in zip(SYMBOLS,pool.map(minute_paths,SYMBOLS)):
            print(s, len(paths),flush=True)



def daily_data(symbol):
    data = pd.read_csv(CACHE/f"top30_{symbol}_daily.csv",index_col=0,parse_dates=True)
    assert data[["Open","High","Low","Close","Adj Close","Dividends","Stock Splits"]].notna().all().all()
    splits = data["Stock Splits"].replace(0,1)
    # Both quote files express prices and dividends per final split-adjusted share.
    data["factor"] = splits.shift(-1,fill_value=1).iloc[::-1].cumprod().iloc[::-1]
    for key in ["Open","Close","High"]:
        data[key] = (data[key]*data.factor).round(2)/data.factor
    return data


def simulate_symbol(symbol, cal, db):
    daily = daily_data(symbol)
    bars = db.execute("""
        select ts::timestamp as stamp,q.open,q.high,q.low,q.close from read_parquet(?) q
        join sessions s on ts::date=s.day and ts::timestamp>=s.start_time and ts::timestamp<s.end_time
        where ts::date>='2022-01-01' and volume>0 order by stamp
    """,[minute_paths(symbol)]).df().set_index("stamp")
    assert bars.index.is_unique
    grouped=bars.groupby(bars.index.normalize())
    highs=grouped.high.max()
    assert daily.loc["2022":].index.equals(highs.index),symbol
    # Check each regular-session series against independently sourced daily closes.
    mismatch=(grouped.close.last()/daily.loc[highs.index,"Close"]-1).abs()
    assert mismatch.quantile(.99)<.015 and mismatch.max()<.10,(symbol,mismatch.nlargest())
    confirmed_high = np.minimum(highs.round(6),daily.High.reindex(highs.index).round(6))
    dividends=daily.Dividends.cumsum()
    falls=-100*daily["Adj Close"].pct_change()
    rows=[]
    for signal,decline in falls.loc["2022-01-10":"2024-12-31"].items():
        if decline<1.5:
            continue
        i=daily.index.get_loc(signal)+1
        entry=daily.index[i]
        buy=daily.Open.iat[i]
        target=daily.Close.iat[i-2]
        factor=daily.factor.iat[i]
        base=dict(symbol=symbol,signal=signal,entry=entry,decline=decline,buy=buy,target=target,entry_factor=factor)
        if buy>=target:
            rows.append(dict(**base,rule="gap_already_recovered"))
            continue
        days=confirmed_high.loc[entry:]
        qualifies=days[days>=round(target,6)]
        touch, execution=pd.NaT, pd.NaT
        if len(qualifies):
            first=qualifies.index[0]
            intraday=bars.high.loc[first:cal.at[first,"end_time"]].round(6)
            touch=intraday.index[intraday>=round(target,6)][0]
            j=bars.index.searchsorted(touch,side="right")
            if j<len(bars):
                execution=bars.index[j]
        deadlines={"through_end":STOP, "18months": daily.index[daily.index.searchsorted(
            entry+pd.DateOffset(months=18),side="right")-1],"20sessions":daily.index[i+19],"60sessions":daily.index[i+59]}
        for rule,deadline in deadlines.items():
            end=cal.at[deadline,"end_time"]
            if pd.notna(execution) and execution<=end:
                end=execution
                sell=bars.open.at[end]
                reason="rebound"
            else:
                sell=daily.Close.at[deadline]
                reason="marked_at_end" if rule=="through_end" else "time_exit"
            div=dividends.at[end.normalize()]-dividends.at[entry]
            low=bars.low.iloc[bars.index.searchsorted(entry):bars.index.searchsorted(end)].min()
            row=dict(**base,rule=rule,exit=end,sell=sell,dividends=div,reason=reason,
                     days=(end.normalize()-entry).days,worst_price_change=min(buy,sell,low)/buy-1)
            for bps in [5,10,25]:
                row[f"net_{bps}bp"]=cash_return(buy*factor,sell*factor,div*factor,bps)
            rows.append(row)
    return pd.DataFrame(rows)


def sleeve(symbol, trades, passive=False):
    """Daily closing equity of one self-financing sleeve during the signal period."""
    daily=daily_data(symbol).loc["2022-01-11":"2024-12-31"]
    cost=.0005
    cash, shares, exit_day, exit_price=10000., 0., None, None
    values={}
    for date,bar in daily.iterrows():
        cash+=shares*bar.Dividends
        if not shares and ((passive and date==daily.index[0]) or (not passive and date in trades.index)):
            qty=floor((cash-1)/(bar.Open*bar.factor*(1+cost)))
            if qty>0:
                shares=qty*bar.factor
                cash-=shares*bar.Open*(1+cost)+1
                if not passive:
                    event=trades.loc[date]
                    exit_day,exit_price=event.exit.normalize(),event.sell
        if shares and (date==exit_day or date==daily.index[-1]):
            price=exit_price if date==exit_day else bar.Close
            cash+=shares*price*(1-cost)-1
            shares=0.
        assert cash>=-1e-6
        values[date]=cash+shares*bar.Close
    return pd.Series(values)


def run():
    schedule=xcals.get_calendar("XNYS").schedule.loc["2022":STOP,["open","close"]]
    cal=schedule.rename(columns={"open":"start_time","close":"end_time"}).copy()
    cal.index=cal.index.tz_localize(None)
    for col in cal:
        cal[col]=cal[col].dt.tz_convert("America/New_York").dt.tz_localize(None)
    db=duckdb.connect(config={"threads":4})
    db.execute("set timezone='America/New_York'")
    db.register("sessions",cal.rename_axis("day").reset_index())
    groups=[]
    for symbol in SYMBOLS:
        g=simulate_symbol(symbol,cal,db)
        groups.append(g)
        print(symbol,len(g),flush=True)
    events=pd.concat(groups,ignore_index=True)
    assert not events.duplicated(["symbol","signal","rule"]).any()
    report=summarize(events)
    events.to_csv(RESULT/"events.csv",index=False)
    report.to_csv(RESULT/"results.csv",index=False)
    pools={}
    for name,low,high in [("about2",1.5,2.5),("atleast4",4,float("inf"))]:
        bucket=events[(events.decline>=low)&(events.decline<high)]
        for rule in ["through_end","20sessions","18months"]:
            frames=[]
            for symbol in SYMBOLS:
                s=bucket[(bucket.symbol==symbol)&(bucket.rule==rule)].set_index("entry")
                frames.append(sleeve(symbol,s))
            pools[name+"_"+rule]=sum(frames)
    pools["buy_hold"]=sum(sleeve(s,None,passive=True) for s in SYMBOLS)
    nav=pd.DataFrame(pools)
    nav.to_csv(RESULT/"portfolio.csv",index_label="date")
    print(report[(report["mode"]=="all") & (report.low.isin([1.5,4,6,8]))].round(4).to_string(index=False))
    print("portfolio total returns",nav.iloc[-1]/300000-1)


if __name__=="__main__":
    prepare()
    run()
