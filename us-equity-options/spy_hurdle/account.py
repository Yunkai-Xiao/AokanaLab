"""Fully funded whole-share long book with explicit costs and dividend receivables."""
import numpy as np
import pandas as pd
from data import SYMS,bars,spreads,OUT,END


class Tape:
    def __init__(self,extended=False):
        frames={s:bars(s,extended) for s in SYMS}
        self.calendar=frames["SPY"].index
        self.c={k:pd.DataFrame({s:f[k] for s,f in frames.items()}).reindex(self.calendar)
                for k in ["open","close","adj","split","distribution"]}
        spin=pd.Timestamp("2026-01-05")
        if spin in self.calendar:
            # Versant distribution, not a 1.067-for-1 share split. Convert the
            # 1/25 entitlement at VSNT's first open with a 50 bp haircut.
            self.c["split"].at[spin,"CMCSA"]=1.
            self.c["distribution"].at[spin,"CMCSA"]=bars("VSNT",True).at[spin,"open"]*.995/25
        assert all(df.loc["2016":END].notna().all().all() for df in self.c.values())
        self.cost=spreads(extended).to_dict()


class Account:
    def __init__(self,tape,stress):
        self.tape=tape
        self.stress=stress
        self.cash=100000.
        self.positions={s:0 for s in SYMS}
        self.pending={}
        self.trades=[]

    def begin(self,d):
        self.cash+=sum(self.pending.pop(k) for k in list(self.pending) if k<=d)
        split=self.tape.c["split"].loc[d]
        dist=self.tape.c["distribution"].loc[d]
        accrued=0.
        for s,n in self.positions.items():
            if n:
                new=n*split[s]
                assert abs(new-round(new))<1e-6
                self.positions[s]=int(round(new))
                accrued+=new*dist[s]
        if accrued:
            due=d+pd.Timedelta(days=30)
            self.pending[due]=self.pending.get(due,0.)+accrued

    def nav(self,marks):
        return self.cash+sum(self.pending.values())+sum(q*marks[s] for s,q in self.positions.items() if q)

    def quote_cost(self,s,q,p,d):
        half=self.tape.cost.get((str(d.to_period("M")),s),np.nan)
        floor=.0025 if self.stress else .0005
        impact=max(floor*p,half if np.isfinite(half) else 2*floor*p)
        total=abs(q)*impact+max(1.,abs(q)*.005)+(max(-q,0)*p*.0001)
        return total,half

    def trade(self,s,delta,p,d):
        if not delta:return
        fee,half=self.quote_cost(s,delta,p,d)
        if delta>0 and delta*p+fee>self.cash:
            delta=max(0,min(delta,int((self.cash-1)/(p+fee/delta))))
            while delta>0 and delta*p+self.quote_cost(s,delta,p,d)[0]>self.cash:
                delta-=1
            if not delta:return
            fee,half=self.quote_cost(s,delta,p,d)
        self.cash-=delta*p+fee
        self.positions[s]+=delta
        self.trades.append((d,s,delta,p,fee,half))
        assert self.cash>=-1e-7 and self.positions[s]>=0


def metrics(series):
    nav=series.to_numpy()
    wealth=nav[-1]/100000
    peak=np.maximum.accumulate(np.r_[100000,nav])[1:]
    return wealth**(252/len(series))-1, float(np.min(nav/peak-1))


PERIODS={"validation":("2020-01-02","2022-12-30"),"test":("2023-01-03",END),"combined":("2020-01-02",END)}


def save(results,records):
    keys=["stage","stress","rule"]
    metrics_rows=[]
    paths={}
    for key,series in results.items():
        cagr,dd=metrics(series)
        metrics_rows.append((*key,cagr,dd,len(series)))
        paths["|".join(map(str,key))]=series
    result=pd.DataFrame(metrics_rows,columns=keys+["CAGR","max_drawdown","sessions"])
    result.to_csv(OUT/"results.csv",index=False)
    pd.DataFrame(paths).to_csv(OUT/"equity_curves.csv")
    pd.DataFrame(records,columns=keys+["date","symbol","units","reference_or_fill","cost","observed_halfspread"]).to_csv(OUT/"fills.csv",index=False)
    print(result.query("stress==True").round(4).to_string(index=False))
