from pathlib import Path
import os
import tempfile
import duckdb
import pandas as pd
import numpy as np
from account import Account


def chains(tape):
    raw=Path(os.environ.get("AOKANA_OPTIONS_DATA",Path(tempfile.gettempdir())/"aokana-listed-options-v1"))/"QQQ_options.parquet"
    prices=tape.c["adj"].QQQ
    vol=prices.pct_change().rolling(63).std()*np.sqrt(252)
    ends=prices.groupby(prices.index.to_period("Q")).tail(1).index
    signals=pd.DataFrame({"signal":ends[(ends>="2019-12")&(ends<="2025-10")]})
    con=duckdb.connect()
    con.register("signals",signals)
    q=con.execute("""
        select q.date,q.contract_id,q.expiration,q.strike,q.delta,q.ask,q.open_interest
        from read_parquet(?) q join signals s on q.date=s.signal
        where q.type='call' and q.bid>0 and q.ask>=q.bid and q.open_interest>=10
          and q.delta between .45 and .9
          and date_diff('day',q.date,q.expiration) between 140 and 220
          and dayofweek(q.expiration)=5 and day(q.expiration) between 15 and 21
        """,[str(raw)]).df()
    targets={}
    for day,chain in q.groupby("date"):
        chain=chain.assign(distance=((chain.expiration-day).dt.days-180).abs(),delta_error=(chain.delta-.70).abs())
        chosen=chain.sort_values(["distance","delta_error","open_interest","contract_id"],ascending=[True,True,False,True]).iloc[0]
        row=chosen.to_dict()
        row["vol"]=vol.at[day]
        row["spot"]=tape.c["close"].QQQ.at[day]
        row["trend"]=bool(prices.at[day]>prices.loc[:day].tail(200).mean())
        targets[prices.index[prices.index.get_loc(day)+1]]=row
    assert len(targets)==len(signals)
    original=[r["contract_id"] for r in targets.values()]
    # OCC memo 53848 reduced outstanding QQQ strikes on 2023-12-27.
    extra=[adjusted_id(r["contract_id"]) for d,r in targets.items()
           if d<pd.Timestamp("2023-12-27")<=r["expiration"]]
    ids=pd.DataFrame({"id":original+extra})
    con.register("chosen",ids)
    marks=con.execute("""select contract_id,date,bid,ask,bid_size,ask_size from read_parquet(?)
                         semi join chosen on contract_id=id""",[str(raw)]).df()
    con.close()
    assert not marks.duplicated(["contract_id","date"]).any()
    return targets,{k:v.set_index("date").sort_index() for k,v in marks.groupby("contract_id")}


def adjusted_id(contract):
    return contract[:-8]+f"{int(contract[-8:])-220:08d}"


def run_call(tape,inputs,start,end,stress,rule):
    targets,chains=inputs
    book=Account(tape,stress)
    dates=tape.calendar[(tape.calendar>=start)&(tape.calendar<=end)]
    units=0
    contract=None
    previous_nav=100000.
    pending=None
    nav={}
    diagnostics=[]
    for day in dates:
        book.begin(day)
        if units and day==pd.Timestamp("2023-12-27"):
            contract=adjusted_id(contract)
        closing=tape.c["close"].loc[day]
        bill=closing.BIL
        if day in targets:
            r=targets[day]
            exposure=min(1.10,.16/r["vol"]) if rule=="call_vol" else .85
            if rule=="call_trend" and not r["trend"]:
                exposure=0.
            size=int(min(previous_nav*exposure/(100*r["spot"]*r["delta"]),
                         previous_nav*.30/(100*r["ask"])))
            pending=(r,size)
        last=day==dates[-1]
        winddown=last
        rolling=pending is not None or winddown
        if units:
            quote=chains[contract].loc[day] if day in chains[contract].index else None
            good=quote is not None and 0<quote.bid<=quote.ask
            if rolling and good and (winddown or contract!=pending[0]["contract_id"]):
                sold=min(units,int(quote.bid_size))
                if sold:
                    fill=quote.bid*(.99 if stress else 1)
                    fee=max(1,sold)+sold*100*fill*.0001
                    book.cash+=sold*100*fill-fee
                    book.trades.append((day,contract,-sold,fill,fee,(quote.ask-quote.bid)/2))
                    units-=sold
                if units:diagnostics.append((day,"delayed_exit",units))
        if last:
            assert units==0, (day,contract,units,chains[contract].tail(3), diagnostics[-6:])
            book.trade("BIL",-book.positions["BIL"],bill,day)
        elif pending and not units and not winddown:
            r,size=pending
            contract=r["contract_id"]
            if day not in chains[contract].index:
                diagnostics.append((day,"missing_entry",0))
                nav[day]=previous_nav=book.nav(closing)
                continue
            quote=chains[contract].loc[day]
            assert 0<quote.bid<=quote.ask
            fill=quote.ask*(1.01 if stress else 1)
            size=min(size,int(quote.ask_size),int(book.nav(closing)*.30/(100*fill)))
            required=size*(100*fill+1)
            if book.cash<required:
                sell=min(book.positions["BIL"],max(0,int(np.ceil((required-book.cash+2)/(bill*.996)))))
                book.trade("BIL",-sell,bill,day)
            size=min(size,int(book.cash/(100*fill+1)))
            if size:
                fee=max(1,size)
                book.cash-=size*100*fill+fee
                book.trades.append((day,contract,size,fill,fee,(quote.ask-quote.bid)/2))
            units=size
            book.trade("BIL",int(max(0,book.cash-1)/bill),bill,day)
            if not size:diagnostics.append((day,"zero_target_or_no_depth",0))
            pending=None
        mark=0.
        if units:
            q=chains[contract].loc[day] if day in chains[contract].index else None
            if q is not None and 0<q.bid<=q.ask:
                mark=q.bid
            else:
                strike=int(contract[-8:])/1000
                mark=max(closing.QQQ-strike,0)
                diagnostics.append((day,"intrinsic_mark_missing_quote",units))
        assert book.cash>=-1e-7 and np.isfinite(mark)
        previous_nav=book.nav(closing)+units*100*mark
        nav[day]=previous_nav
    return pd.Series(nav),book.trades,diagnostics
