"""Independent earlier history and volume-constrained, whole-share CEF execution."""
from concurrent.futures import ThreadPoolExecutor
import numpy as np
import pandas as pd
import requests
from cef_discount import GROUPS, targets
from share_classes import history
from etf_search import OUT, get_data, stats
from quant_research import paired_interval


def extended(symbol):
    path=OUT/f"long_{symbol}.csv"
    if not path.exists():
        r=requests.get(f"https://query1.finance.yahoo.com/v8/finance/chart/{symbol}",
                       params=dict(period1=1072915200,period2=1793491200,interval="1d"),
                       headers={"User-Agent":"Mozilla/5.0"},timeout=45)
        r.raise_for_status()
        c=r.json()["chart"]["result"][0]
        dt=pd.to_datetime(c["timestamp"],unit="s",utc=True).tz_convert("America/New_York").tz_localize(None).normalize()
        f=pd.DataFrame(c["indicators"]["quote"][0],index=dt)
        f["adj"]=c["indicators"]["adjclose"][0]["adjclose"]
        f[["close","adj","volume"]].to_csv(path)
    return pd.read_csv(path,index_col=0,parse_dates=True)


def execute(prices,distribution,capacity,orders,rf,capital,fee):
    n=len(prices.columns)
    held=np.zeros(n,dtype=int)
    goal=held.copy()
    balance=last=capital
    daily,events=[],[]
    days=prices.index
    jobs=orders.reindex(days)
    # Portfolio starts in cash; initialize at the first close from the last known signal.
    jobs.iloc[0]=orders.loc[:days[0]].iloc[-1]
    for i,(p,div,limit,w) in enumerate(zip(prices.to_numpy(),distribution.to_numpy(),capacity.to_numpy(),jobs.to_numpy())):
        balance=balance*(1+rf.iloc[i])+held@div
        nav=balance+held@p
        if np.isfinite(w[0]):
            goal=np.floor(w*nav/p).astype(int)
        max_shares=np.floor(limit/p).astype(int)
        sale=np.minimum(np.maximum(held-goal,0),max_shares)
        balance+=sale@p*(1-fee)
        held-=sale
        buy=np.minimum(np.maximum(goal-held,0),max_shares)
        needed=buy@p*(1+fee)
        if needed>balance:
            buy=np.floor(buy*max(balance,0)/needed).astype(int)
        balance-=buy@p*(1+fee)
        held+=buy
        nav=balance+held@p
        assert balance>=-1e-6 and (held>=0).all() and ((sale+buy)*p<=limit+1e-6).all()
        daily.append(nav/last-1)
        last=nav
        if np.any(sale+buy):
            for j in np.flatnonzero(sale+buy):
                events.append((days[i],prices.columns[j],int(buy[j]-sale[j]),p[j],fee*p[j]*(sale[j]+buy[j])))
    return pd.Series(daily,index=days),events


def main():
    all_names=GROUPS["Flaherty"]
    syms=all_names+["X"+s+"X" for s in all_names]
    with ThreadPoolExecutor(max_workers=4) as pool:
        data=dict(zip(syms,pool.map(extended,syms)))
    close=pd.DataFrame({s:data[s].close for s in all_names})
    adj=pd.DataFrame({s:data[s].adj for s in all_names})
    vols=pd.DataFrame({s:data[s].volume*close[s] for s in all_names})
    nav=pd.DataFrame({s:data["X"+s+"X"].close for s in all_names})
    prem=close/nav-1
    # Cash equivalent of the vendor's split-adjusted total-return adjustment on ex-date.
    distributions=close*(adj.div(adj.shift())/close.div(close.shift())-1)
    cap=np.minimum(vols,vols.shift().rolling(20).mean())*.01
    p=get_data()
    bills=p.BIL.pct_change()
    results,series,events=[],{},[]
    for stage,lo,hi in [("prehistory","2008","2012"),("validation","2018","2022"),("late","2023","2026-10")]:
        names=[s for s in all_names if stage!="prehistory" or s!="DFP"]
        px=close[names].loc[lo:hi]
        assert px.notna().all().all() and distributions[names].loc[px.index].notna().all().all()
        assert cap[names].loc[px.index].notna().all().all() and bills.loc[px.index].notna().all()
        for delay in [1,2]:
            schedule=targets(prem[names],126,delay,{"Flaherty":names},"2007" if stage=="prehistory" else "2015")
            for capital in [10000,100000]:
                for fee in [.0025,.005]:
                    for label,w in [("rotate",schedule),("passive",schedule*0+1/len(names))]:
                        r,log=execute(px,distributions[names].loc[px.index],cap[names].loc[px.index],w,bills.loc[px.index],capital,fee)
                        key=f"{stage}_{delay}_{capital}_{fee}_{label}"
                        series[key]=r
                        events.extend([(key,*rec) for rec in log])
                        results.append(dict(stage=stage,delay=delay,capital=capital,fee=fee,strategy=label,
                                            terminal=capital*(1+r).prod(),**stats(r,bills)))
    report=pd.DataFrame(results)
    report.to_csv(OUT/"cef_capacity.csv",index=False)
    pd.DataFrame(events,columns=["book","date","symbol","shares","reference_close","cost"]).to_csv(OUT/"cef_fills.csv",index=False)
    histories=pd.DataFrame(series)
    histories.to_csv(OUT/"cef_capacity_daily.csv")
    v=report.pivot(index=["stage","delay","capital","fee"],columns="strategy",values="CAGR")
    print((v.rotate-v.passive).unstack("stage").round(4))
    print(report.query("delay==1 and capital==10000 and fee==0.0025").round(4).to_string(index=False))
    for stage in ["prehistory","validation","late"]:
        x=histories[[f"{stage}_1_10000_0.0025_{k}" for k in ["rotate","passive"]]].dropna()
        m=(1+x).groupby(x.index.to_period("M")).prod()-1
        print(stage,"CI",paired_interval(m.iloc[:,0],m.iloc[:,1]))


if __name__=="__main__":
    main()
