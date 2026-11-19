"""Prior-close integer orders; delayed distribution cash; next-open fill stress."""
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
import numpy as np
import pandas as pd
import requests
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.ticker import PercentFormatter

from cef_audit import sponsor
from cef_discount import targets,GROUPS
from etf_search import OUT,stats


def bars(symbol):
    path=OUT/f"tradecheck_{symbol}.csv"
    if not path.exists():
        r=requests.get(f"https://query1.finance.yahoo.com/v8/finance/chart/{symbol}",
                       params=dict(period1=1072915200,period2=1795046400,interval="1d"),
                       headers={"User-Agent":"Mozilla/5.0"},timeout=45)
        r.raise_for_status()
        c=r.json()["chart"]["result"][0]
        ix=pd.to_datetime(c["timestamp"],unit="s",utc=True).tz_convert("America/New_York").tz_localize(None).normalize()
        d=pd.DataFrame(c["indicators"]["quote"][0],index=ix)
        d["adj"]=c["indicators"]["adjclose"][0]["adjclose"]
        d.loc[:"2026-11-18",["open","close","volume","adj"]].to_csv(path)
    return pd.read_csv(path,index_col=0,parse_dates=True)


def backtest(tape,schedule,rf,lo,hi,mode,capital,fee,budget):
    names=list(schedule.columns)
    c=tape["close"][names]
    weights=schedule if mode=="close" else schedule.reindex(c.index).shift().dropna()
    dates=c.loc[lo:hi].index
    orders=weights.reindex(dates)
    orders.iloc[0]=weights.loc[:dates[0]].iloc[-1]
    ref=c.shift().loc[dates].to_numpy()
    price=tape[mode][names].loc[dates].to_numpy()
    marking=c.loc[dates].to_numpy()
    capacities=tape["capacity"][names].loc[dates].to_numpy()
    distributions=tape["distributions"][names].loc[dates].to_numpy()
    assert np.isfinite([ref,price,marking,capacities,distributions]).all()
    held=np.zeros(len(names),dtype=int)
    desired=held.copy()
    balance=last=capital
    receivable=0.
    pending={}
    ret=[]
    ledger=[]
    for i,day in enumerate(dates):
        balance*=1+rf.at[day]
        # Accrue the implied ex-dividend return on existing shares; keep the cash
        # unavailable to buy new positions for a conservative 30 calendar days.
        payment=pending.pop(i,0)
        balance+=payment
        receivable-=payment
        div=float(held@distributions[i])
        pay_index=dates.searchsorted(day+pd.Timedelta(days=30))
        pending[pay_index]=pending.get(pay_index,0)+div
        receivable+=div
        w=orders.iloc[i].to_numpy()
        if np.isfinite(w[0]):
            desired=np.floor(last*budget*w/ref[i]).astype(int)
        # Day volume is only an ex-post ceiling on fills; desired orders use no day-t data.
        limit=np.floor(capacities[i]/price[i]).astype(int)
        sold=np.minimum(np.maximum(held-desired,0),limit)
        balance+=(sold@price[i])*(1-fee)
        held-=sold
        bought=np.minimum(np.maximum(desired-held,0),limit)
        cost=bought@price[i]*(1+fee)
        if cost>balance:
            bought=np.floor(bought*max(balance,0)/cost).astype(int)
        balance-=bought@price[i]*(1+fee)
        held+=bought
        nav=balance+receivable+held@marking[i]
        assert balance>=-1e-6 and min(held)>=0
        ret.append(nav/last-1)
        last=nav
        for j in np.flatnonzero(sold+bought):
            ledger.append((day,names[j],bought[j]-sold[j],price[i,j]))
    return pd.Series(ret,index=dates),ledger


def main():
    universe=GROUPS["Flaherty"]
    symbols=universe+["X"+s+"X" for s in universe]+["BIL","SPY"]
    with ThreadPoolExecutor(max_workers=4) as pool:
        data=dict(zip(symbols,pool.map(bars,symbols)))
    tape={k:pd.DataFrame({s:data[s][k] for s in universe}) for k in ["open","close","adj","volume"]}
    c=tape["close"]
    dv=tape["volume"]*c
    tape["capacity"]=.01*np.minimum(dv,dv.shift().rolling(20).mean())
    tape["distributions"]=c*(tape["adj"].div(tape["adj"].shift())/c.div(c.shift())-1)
    # Rounding noise in adjusted quotes is immaterial to ex-date distributions.
    tape["distributions"]=tape["distributions"].where(tape["distributions"].abs()>.0001,0)
    bills=data["BIL"].adj.pct_change()
    published=pd.DataFrame({s:sponsor(s).NAV for s in universe}).reindex(c.index).ffill()
    premium=c/published-1
    rows,daily,logs=[],{},[]
    for stage,lo,hi in [("crisis","2008","2012"),("validation","2018","2022"),
                         ("late","2023","2026-10"),("continuous","2015","2026-10"),
                         ("november","2026-11-02","2026-11-18")]:
        names=[s for s in universe if stage!="crisis" or s!="DFP"]
        schedule=targets(premium[names],126,1,{"group":names},"2007" if stage=="crisis" else "2014-06")
        # November 18 was a Wednesday; this data cutoff is not a weekly auction.
        schedule=schedule.drop(pd.Timestamp("2026-11-18"),errors="ignore")
        for mode in ["close","open"]:
            for fee in [.0025,.005]:
                for budget in [1.,.25]:
                    for label,w in [("rotate",schedule),("passive",schedule*0+1/len(names))]:
                        r,ledger=backtest(tape,w,bills,lo,hi,mode,10000,fee,budget)
                        key=f"{stage}_{mode}_{fee}_{budget}_{label}"
                        daily[key]=r
                        if fee==.0025 and budget==1 and mode=="close":
                            logs.extend([(key,*record) for record in ledger])
                        rows.append(dict(stage=stage,mode=mode,fee=fee,budget=budget,strategy=label,
                                         total=(1+r).prod()-1,**stats(r,bills)))
    result=pd.DataFrame(rows)
    result.to_csv(OUT/"cef_trade_check.csv",index=False)
    pd.DataFrame(logs,columns=["book","date","symbol","signed_shares","reference_price"]).to_csv(OUT/"cef_trade_check_fills.csv",index=False)
    baseline=result.query("mode=='close' and fee==.0025 and budget==1")
    print(baseline.round(4).to_string(index=False))
    t=result.query("budget==1 and stage!='november'").pivot(index=["mode","fee","stage"],columns="strategy",values="CAGR")
    print("net annual edge", (t.rotate-t.passive).unstack("stage").round(4))
    print("November observations",len(daily["november_close_0.0025_1.0_rotate"]))
    print("25% risk sleeve",result.query("mode=='close' and fee==.0025 and budget==.25 and strategy=='rotate'")[["stage","CAGR","DD"]].round(4).to_string(index=False))
    series=pd.DataFrame(daily)
    series.to_csv(OUT/"cef_trade_check_daily.csv")
    base="continuous_close_0.0025_1.0_"
    graph=pd.DataFrame({"Discount rotation":series[base+"rotate"].dropna(),"Same funds, equal weight":series[base+"passive"].dropna()})
    graph["SPY"]=data["SPY"].adj.pct_change().reindex(graph.index)
    curves=(1+graph).cumprod()
    fig,axes=plt.subplots(2,1,figsize=(9,6.3),sharex=True,layout="constrained")
    colors=["#1765a0","#ad6435","#354336"]
    for col,color in zip(curves,colors):
        axes[0].plot(10000*curves[col],label=col,color=color,lw=1.4)
        axes[1].plot(curves[col]/curves[col].cummax().clip(lower=1)-1,color=color,lw=1.1)
    axes[0].set(ylabel="USD",title="Flaherty fund discount rotation | January 2015 to October 2026")
    axes[0].legend()
    axes[1].set(ylabel="Drawdown from peak")
    axes[1].yaxis.set_major_formatter(PercentFormatter(1))
    for ax in axes:
        ax.grid(alpha=.18)
    fig.savefig(OUT/"cef_execution.png",dpi=145)


if __name__=="__main__":
    main()
