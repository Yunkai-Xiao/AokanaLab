from pathlib import Path
import os
import tempfile
import duckdb
import numpy as np
import pandas as pd
from calls import adjusted_id
from account import Account


def select_legs(t):
    signals=t.c["close"].QQQ.groupby(t.calendar.to_period("Q")).tail(1).loc["2019-12":"2025-10"].rename("spot").to_frame()
    signals.index.name="signal"
    days=signals.reset_index()
    raw=Path(os.environ.get("AOKANA_OPTIONS_DATA",Path(tempfile.gettempdir())/"aokana-listed-options-v1"))/"QQQ_options.parquet"
    con=duckdb.connect()
    con.register("days",days)
    df=con.execute("""select q.date,q.type,q.contract_id,q.expiration,q.strike,q.bid,q.ask,d.spot
        from read_parquet(?) q join days d on q.date=d.signal
        where q.bid>0 and q.ask>=q.bid and q.open_interest>=10 and dayofweek(q.expiration)=5
        and day(q.expiration) between 15 and 21 and date_diff('day',q.date,q.expiration) between 100 and 200""",[str(raw)]).df()
    plans={}
    names=set()
    for day,chain in df.groupby("date"):
        expiry=chain.expiration.min()
        chain=chain[chain.expiration.eq(expiry)]
        legs={}
        for side,m in [("put",.95),("call",1.15)]:
            options=chain[chain.type.eq(side)]
            row=options.loc[(options.strike/options.spot-m).abs().idxmin()]
            legs[side]=row.contract_id
            names.add(row.contract_id)
            if day<pd.Timestamp("2023-12-27")<=expiry:names.add(adjusted_id(row.contract_id))
        plans[t.calendar[t.calendar.get_loc(day)+1]]=legs
    assert len(plans)==len(days),(len(plans),len(days))
    ids=pd.DataFrame({"id":sorted(names)})
    con.register("ids",ids)
    quotes=con.execute("""select contract_id,date,bid,ask,bid_size,ask_size from read_parquet(?)
                           semi join ids on contract_id=id""",[str(raw)]).df()
    con.close()
    marks={k:v.set_index("date") for k,v in quotes.groupby("contract_id")}
    return plans,marks


def run_hedge(t,inputs,lo,hi,stress,collar):
    plans,marks=inputs
    a=Account(t,stress)
    dates=t.calendar[(t.calendar>=lo)&(t.calendar<=hi)]
    pending=None
    pos={}
    units=0
    prior_nav=100000.
    paths,issues={},[]
    def quote(s,day):
        return marks[s].loc[day] if day in marks[s].index else None
    def price(s,q,sign):
        # Holder buys at ask and sells at bid. Include a premium haircut under stress.
        return q.ask*(1.01 if stress else 1) if sign>0 else q.bid*(.99 if stress else 1)
    def option_fill(day,s,count,px):
        fee=max(1,abs(count))+.0001*max(-count,0)*100*px
        a.cash-=count*100*px+fee
        a.trades.append((day,s,count,px,fee,np.nan))
    for day in dates:
        prev=t.calendar[t.calendar.get_loc(day)-1]
        px=t.c["close"].loc[day]
        spot=px.QQQ
        if units and "call" in pos:
            s=pos["call"]
            strike=int(s[-8:])/1000
            prior_spot=t.c["close"].at[prev,"QQQ"]
            prev_q=quote(s,prev)
            div=t.c["distribution"].at[day,"QQQ"]
            if div>.01 and prior_spot>strike and prev_q is not None and prev_q.bid>0 and prev_q.bid-(prior_spot-strike)<=div:
                a.positions["QQQ"]-=units*100
                a.cash+=units*100*strike-units
                a.trades.append((day,"QQQ",-100*units,strike,float(units),np.nan))
                del pos["call"]
                issues.append((day,"early_assignment",units))
        a.begin(day)
        if units and day==pd.Timestamp("2023-12-27"):
            pos={side:adjusted_id(s) for side,s in pos.items()}
        if day in plans:
            pending=plans[day]
        last=day==dates[-1]
        if units and (pending or last):
            chain={side:quote(s,day) for side,s in pos.items()}
            short=chain.get("call")
            can_close="call" not in pos or (short is not None and short.ask>0 and short.ask_size>=units)
            if can_close:
                # Unwind the covered shares and their options together. Charge
                # stock execution costs again if the next package is purchased.
                a.trade("QQQ",-a.positions["QQQ"],spot,day)
                for side,s in pos.items():
                    q=chain[side]
                    direction=1 if side=="call" else -1
                    if side=="put" and (q is None or q.bid<=0 or q.bid_size<units):
                        fill=0.
                        issues.append((day,"long_residual_written_off",units))
                    else: fill=price(s,q,direction)
                    option_fill(day,s,direction*units,fill)
                units=0
                pos={}
            else:issues.append((day,"postponed_roll",units))
        if not units and (pending or last):
            if last:
                for s in ["QQQ","BIL"]:a.trade(s,-a.positions[s],px[s],day)
            else:
                legs={side:s for side,s in pending.items() if side=="put" or collar}
                chain={side:quote(s,day) for side,s in legs.items()}
                valid=all(q is not None and q.ask>=q.bid>0 for q in chain.values())
                if valid:
                    debit=price(legs["put"],chain["put"],1)
                    if collar:debit-=price(legs["call"],chain["call"],-1)
                    # Use prior close for requested units; cap by available cash and today's quotes.
                    lot=100*(spot+debit)+3+100*spot*(.0025 if stress else .0005)
                    cap=int(min(prior_nav/(100*t.c["close"].at[prev,"QQQ"]),a.nav(px)/(lot+3)))
                    size=min(cap,int(chain["put"].ask_size))
                    if collar:size=min(size,int(chain["call"].bid_size))
                    a.trade("BIL",-a.positions["BIL"],px.BIL,day)
                    a.trade("QQQ",size*100-a.positions["QQQ"],spot,day)
                    size=min(size,a.positions["QQQ"]//100)
                    while size and size*(debit*100+3)>a.cash:size-=1
                    a.trade("QQQ",size*100-a.positions["QQQ"],spot,day)
                    for side,s in legs.items():
                        direction=1 if side=="put" else -1
                        if size:option_fill(day,s,direction*size,price(s,chain[side],direction))
                    units=size
                    pos=legs if size else {}
                    if not size:issues.append((day,"no_entry",0))
                    a.trade("BIL",int(max(0,a.cash-1)/px.BIL),px.BIL,day)
                    pending=None
                else:issues.append((day,"missing_entry",0))
        value=a.nav(px)
        for side,s in pos.items():
            q=quote(s,day)
            if q is not None and q.ask>=q.bid and q.ask>0:
                mark=q.bid if side=="put" else -q.ask
            else:
                k=int(s[-8:])/1000
                if side=="put":mark=max(k-spot,0)
                else:
                    hist=marks[s].loc[:prev].query("ask>0").iloc[-1]
                    extra=max(0,hist.ask-max(t.c["close"].at[hist.name,"QQQ"]-k,0))
                    mark=-(max(spot-k,0)+extra)
                issues.append((day,"missing_mark_"+side,units))
            value+=100*units*mark
        assert a.cash>=-1e-5 and a.positions["QQQ"]>=0
        paths[day]=prior_nav=value
    assert units==0
    return pd.Series(paths),a.trades,issues
