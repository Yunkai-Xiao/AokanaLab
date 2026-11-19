"""Capped risk reversal with stock hedges; real bids and asks on four legs."""
import numpy as np
import pandas as pd

from cef_execution import extended
from listed_spreads import extract
from etf_search import OUT,get_data,stats

SIGNS=np.array([-1.,1.,1.,-1.])  # short near put, long far put, long near call, short far call


def values(df):
    b,a=df.bid.to_numpy(),df.ask.to_numpy()
    return (b+a)/2, (np.isfinite(b+a)&(a>=b)&(b>=0)&(a>0)).all()


def run(sym,legs,quotes,rf,stock,stress):
    joined=legs[legs.side=="put"].merge(legs[legs.side=="call"],on=["signal","entry","exit","trading_exp"],suffixes=("_p","_c"))
    schedule={}
    for row in joined.itertuples(index=False):
        contracts=[row.short_p,row.long_p,row.short_c,row.long_c]
        # Contract IDs have the OCC expiry date immediately before C/P and strike.
        if len({s[-15:-9] for s in contracts})!=1:
            continue
        chain=quotes.loc[contracts].reset_index().pivot(index="date",columns="contract_id")
        schedule[row.entry]=(row,contracts,chain)
    qty=shares=0
    mark=0.
    wealth=100000.
    price=stock.close
    total_move=stock.adj.pct_change()*price.shift()
    pnl,ledger={},[]
    weeks=rf.index.to_period("W-FRI")
    fridays=set(pd.Series(rf.index,index=rf.index).groupby(weeks).last())
    def get(day):
        if day not in chain.index:
            return None
        return chain.loc[day].unstack(0).reindex(contracts)
    for day,cash in rf.items():
        prev=wealth
        idx=stock.index.get_loc(day)
        prior=stock.index[idx-1]
        collateral=0 if not qty else 100*qty*row.width_p
        short_value=max(0,-shares*price.at[prior])
        cash_base=wealth-qty*100*mark-max(0,shares*price.at[prior])-.5*short_value-collateral
        wealth+=max(cash_base,0)*cash - short_value*(.02 if stress else .01)/252
        wealth+=shares*total_move.at[day]
        target=shares
        if qty==0 and day in schedule:
            row,contracts,chain=schedule[day]
            df=get(day)
            lag=get(prior)
            if df is not None and lag is not None and values(df)[1]:
                d=lag.delta.to_numpy()
                valid_delta=np.isfinite(d).all() and (np.abs(d)<=1).all() and (d[:2]<=0).all() and (d[2:]>=0).all()
                sizes=np.where(SIGNS>0,df.ask_size,df.bid_size)
                if np.isfinite(sizes).all() and valid_delta:
                    # Include a net debit in the capital-at-risk denominator.
                    fill=np.where(SIGNS>0,df.ask,df.bid)+SIGNS*(.01 if stress else 0)
                    debit=SIGNS@fill
                    risk=max(row.width_p+debit,row.width_p)
                    qty=int(min(wealth*.05/(risk*100),sizes.min()))
                    if qty:
                        mark=SIGNS@values(df)[0]
                        wealth+=qty*(100*(mark-debit)-2.60)
                        target=round(-100*qty*(SIGNS@d))
                        ledger.append((day,"open",qty))
        elif qty:
            df=get(day)
            valid=df is not None and values(df)[1]
            if valid:
                new=SIGNS@values(df)[0]
                wealth+=qty*100*(new-mark)
                mark=new
            if day>=row.exit:
                can_buy=valid and (df.ask_size.to_numpy()[SIGNS<0]>=qty).all()
                if can_buy or day==row.trading_exp:
                    if can_buy:
                        proceeds=np.where(SIGNS<0,df.ask,np.where(df.bid_size>=qty,df.bid,0))
                        exit_value=SIGNS@proceeds-4*(.01 if stress else 0)
                    else:
                        exit_value=row.expiry_value_c-row.expiry_value_p-4*(.01 if stress else 0)
                    wealth+=qty*(100*(exit_value-mark)-2.60)
                    ledger.append((day,"close" if can_buy else "expiry_proxy",qty))
                    qty,mark,target=0,0.,0
            elif day in fridays:
                lag=get(prior)
                if lag is not None and lag.delta.notna().all() and (lag.delta.abs()<=1).all():
                    target=round(-100*qty*(SIGNS@lag.delta.to_numpy()))
        wealth-=abs(target-shares)*price.at[day]*(.001 if stress else .0005)
        shares=target
        pnl[day]=wealth/prev-1
    assert not qty and shares==0
    return pd.Series(pnl),pd.DataFrame(ledger,columns=["date","event","contracts"])


def main():
    rf=get_data().BIL.pct_change()
    rows,logs,histories=[],[],{}
    for sym in ["SPY","QQQ","IWM"]:
        legs,quotes,_=extract(sym)
        stock=extended(sym)
        for stress in [False,True]:
            r,log=run(sym,legs,quotes,rf.loc["2012-01-03":"2025-11-21"],stock,stress)
            logs.append(log.assign(symbol=sym,stress=stress))
            histories[f"{sym}_{stress}"]=r
            for stage,lo,hi in [("early","2012","2017"),("validation","2018","2022"),("late","2023","2025")]:
                ret=r.loc[lo:hi]
                rows.append(dict(symbol=sym,stress=stress,stage=stage,
                                 opened=log[log.event.eq("open")].set_index("date").loc[lo:hi].shape[0],
                                 bills=stats(rf.loc[ret.index],rf)["CAGR"],**stats(ret,rf)))
    report=pd.DataFrame(rows)
    report.to_csv(OUT/"skew_summary.csv",index=False)
    pd.concat(logs).to_csv(OUT/"skew_events.csv",index=False)
    pd.DataFrame(histories).to_csv(OUT/"skew_daily.csv")
    print(report.query("stress==True").round(4).to_string(index=False))


if __name__=="__main__":
    main()
