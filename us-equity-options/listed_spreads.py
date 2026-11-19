"""Historical displayed-quote credit verticals. Requires duckdb and the data-v1 parquets."""
from pathlib import Path
import os
import tempfile

import duckdb
import numpy as np
import pandas as pd

from etf_search import OUT, get_data, stats

DATA = Path(os.environ.get("AOKANA_OPTIONS_DATA", Path(tempfile.gettempdir())/"aokana-listed-options-v1"))


def cycles(spot):
    dates = spot.index
    records = []
    for month in pd.period_range("2008-01",dates[-1].to_period("M"),freq="M"):
        friday = month.start_time + pd.offsets.WeekOfMonth(week=2,weekday=4)
        expiry = (month+1).start_time + pd.offsets.WeekOfMonth(week=2,weekday=4)
        if expiry >= dates[-1] or friday < dates[0]:
            continue
        i = dates.searchsorted(friday,side="right")-1
        j = dates.searchsorted(expiry,side="right")-1
        records.append((dates[i],dates[i+1],dates[j-2],dates[j],expiry,expiry+pd.Timedelta(days=1)))
    return pd.DataFrame(records,columns=["signal","entry","exit","trading_exp","friday","saturday"])


def extract(sym):
    con = duckdb.connect()
    underlying = str(DATA/f"{sym}_underlying.parquet")
    spot = con.execute("select date, close from read_parquet(?) order by date",[underlying]).df()
    spot.index = pd.to_datetime(spot.pop("date"))
    spot = spot.close.astype(float)
    frame = cycles(spot)
    path = str(DATA/f"{sym}_options.parquet")
    con.register("cycles",frame)
    quotes = con.execute("""
      select c.signal, q.expiration, q.strike,q.type,q.contract_id,q.bid,q.ask,q.open_interest
      from read_parquet(?) q join cycles c on q.date=c.signal
      and q.expiration in (c.friday,c.saturday,c.trading_exp)
      where q.ask>=q.bid and q.bid>0 and q.open_interest>=10
      order by q.strike,q.contract_id""",[path]).df()
    returns = np.log(spot).diff()
    volatility = returns.rolling(21).std()
    forward = np.log(spot.shift(-21)/spot) / volatility
    groups = dict(tuple(quotes.groupby("signal")))
    legs = []
    for row in frame.itertuples(index=False):
        chain = groups.get(row.signal)
        if chain is None:
            continue
        for side,ratios in [("put",(.95,.90)),("call",(1.05,1.10))]:
            q = chain.loc[chain.type.eq(side)]
            if q.empty:
                continue
            s = spot.at[row.signal]
            short = q.iloc[(q.strike-s*ratios[0]).abs().argmin()]
            same = q[q.expiration.eq(short.expiration)]
            long = same.iloc[(same.strike-s*ratios[1]).abs().argmin()]
            spread = (short.strike-long.strike)*(1 if side=="put" else -1)
            if spread<=0 or max(abs(short.strike/s-ratios[0]),abs(long.strike/s-ratios[1])) > .0125:
                continue
            end = spot.index.get_loc(row.signal)-21
            draws = forward.iloc[:end+1].dropna().tail(2520)
            if len(draws)<252:
                continue
            scenarios = s * np.exp(draws * volatility.at[row.signal])
            losses = (short.strike-scenarios)*(1 if side=="put" else -1)
            intrinsic = (short.strike-spot.at[row.trading_exp])*(1 if side=="put" else -1)
            legs.append(dict(**row._asdict(),side=side,short=short.contract_id,long=long.contract_id,
                             width=spread,expiry_value=np.clip(intrinsic,0,spread),loss=losses.clip(0,spread).mean()))
    legs = pd.DataFrame(legs)
    ids = pd.Series(pd.unique(legs[["short","long"]].to_numpy().ravel()),name="id").to_frame()
    con.register("ids",ids)
    marks = con.execute("""
      select date,contract_id,bid,ask,bid_size,ask_size,delta from read_parquet(?) q
      semi join ids on q.contract_id=ids.id order by date""",[path]).df()
    assert not marks.duplicated(["date","contract_id"]).any()
    con.close()
    return legs,marks.set_index(["contract_id","date"]),len(frame)


def simulate(legs, quotes, cash, timed, stress):
    # Risk budget based on gross strike width; no reinvestment of collateral credit.
    wealth = 100000.
    cycles_by_day = {r.entry:r for r in legs.itertuples(index=False)}
    position = None
    returns,ledger = {},[]
    for day,rf in cash.items():
        previous = wealth
        wealth *= 1+rf
        if position is None and day in cycles_by_day:
            row = cycles_by_day[day]
            try:
                short,long = quotes.loc[(row.short,day)],quotes.loc[(row.long,day)]
            except KeyError:
                ledger.append((day,"missing_entry",0,0))
                returns[day]=wealth/previous-1
                continue
            valid = (0 <= short.bid <= short.ask and 0 < long.ask and 0 <= long.bid <= long.ask)
            # Additional one cent per leg in stress, atop natural bid/ask crossing.
            credit = short.bid-long.ask-2*stress
            count = int(min(wealth*.05/(100*row.width),short.bid_size,long.ask_size))
            if valid and count>0 and 0<credit<row.width and (not timed or credit-.026>1.5*row.loss):
                position = (row,count,credit)
                wealth -= 1.30*count
                ledger.append((day,"opened",count,credit))
            else:
                ledger.append((day,"size_quote_or_filter_skip",0,credit))
        if position:
            row,count,mark = position
            try:
                short,long = quotes.loc[(row.short,day)],quotes.loc[(row.long,day)]
                valid = (0<=short.bid<=short.ask and short.ask>0 and 0<=long.bid<=long.ask)
            except KeyError:
                valid=False
            can_cover = valid and short.ask_size>=count
            if (day>=row.exit and can_cover) or day==row.trading_exp:
                # Close the liability even if the hedge has no bid. Discard the
                # residual hedge value conservatively. Retry insufficient asks.
                if can_cover:
                    sale = long.bid if long.bid_size>=count else 0.
                    debit = short.ask-sale+2*stress
                    event = "closed" if sale else "closed_hedge_at_zero"
                else:
                    debit = row.expiry_value+2*stress
                    event = "expiry_intrinsic_proxy"
                wealth += (mark-debit)*100*count-1.30*count
                ledger.append((day,event,count,debit))
                position=None
            else:
                midpoint=(short.ask+short.bid-long.bid-long.ask)/2 if valid else mark
                midpoint=np.clip(midpoint,0,row.width)
                wealth += (mark-midpoint)*100*count
                position=(row,count,midpoint)
        returns[day]=wealth/previous-1
    assert position is None
    return pd.Series(returns),pd.DataFrame(ledger,columns=["date","event","contracts","price"])


def main():
    cash = get_data().BIL.pct_change()
    rows, all_daily, logs = [],{},[]
    for sym in ["SPY","QQQ","IWM"]:
        legs,quotes,total = extract(sym)
        print(sym,"scheduled",total,"eligible",legs.groupby("side").size().to_dict(),flush=True)
        for side,group in legs.groupby("side"):
            # Common starting cash and ending date for the filtered and always-on variants.
            rf=cash.loc[group.entry.min():group.trading_exp.max()]
            for timed in [False,True]:
                for stress in [0.,.01]:
                    daily,log=simulate(group,quotes,rf,timed,stress)
                    name=f"{sym}_{side}_{int(timed)}_{stress:g}"
                    all_daily[name]=daily
                    logs.append(log.assign(strategy=name))
                    for period,lo,hi in [("early","2008","2017"),("validation","2018","2022"),("late","2023","2025")]:
                        sub=daily.loc[lo:hi]
                        rows.append(dict(sym=sym,side=side,timed=timed,stress=stress,period=period,
                                         opened=log.loc[log.event.eq("opened")].set_index("date").loc[lo:hi].shape[0],
                                         cash_cagr=stats(rf.loc[sub.index],rf)["CAGR"],**stats(sub,rf)))
    summary=pd.DataFrame(rows)
    summary.to_csv(OUT/"listed_summary.csv",index=False)
    pd.DataFrame(all_daily).to_csv(OUT/"listed_daily.csv")
    pd.concat(logs).to_csv(OUT/"listed_events.csv",index=False)
    print(summary.query("stress>0 and period!='early'").round(4).to_string(index=False))


if __name__=="__main__":
    main()
