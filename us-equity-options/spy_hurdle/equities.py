import numpy as np
import pandas as pd
from account import Account
from data import STOCKS


def plans(tape):
    adj=tape.c["adj"][STOCKS]
    ret=adj.pct_change()
    score=(np.log(adj.shift(21)/adj.shift(126))+np.log(adj.shift(21)/adj.shift(252)))/2
    trend=adj>adj.rolling(200).mean()
    month_end=adj.groupby(adj.index.to_period("M")).tail(1).index
    result={k:{} for k in ["momentum_vol","momentum_trend","equal_stocks"]}
    for d in month_end[month_end>="2017"]:
        i=adj.index.get_loc(d)+1
        if i==len(adj):continue
        execute=adj.index[i]
        leaders=score.loc[d].nlargest(4).index
        vol=ret[leaders].loc[:d].tail(63).mean(axis=1).std()*np.sqrt(252)
        result["momentum_vol"][execute]={s:min(1,.16/vol)/4 for s in leaders}
        result["momentum_trend"][execute]={s:.25 for s in leaders if trend.loc[d,s]}
        result["equal_stocks"][execute]={s:1/len(STOCKS) for s in STOCKS}
    return result


def run_stock(tape,plan,start,end,stress):
    book=Account(tape,stress)
    path={}
    dates=tape.calendar[(tape.calendar>=start)&(tape.calendar<=end)]
    for d in dates:
        i=tape.calendar.get_loc(d)
        prev=tape.calendar[i-1]
        marks=tape.c["close"].loc[d]
        previous=tape.c["close"].loc[prev]
        budget=book.nav(previous)
        book.begin(d)
        if d in plan or d==dates[0]:
            known=d if d in plan else max(k for k in plan if k<=d)
            w=plan[known].copy()
            w["BIL"]=max(0,1-sum(w.values()))
            p=tape.c["open"].loc[d]
            desired={s:int(w.get(s,0)*budget/(previous[s]/tape.c["split"].at[d,s])) for s in book.positions}
            change={s:q-book.positions[s] for s,q in desired.items()}
            for s in sorted(change,key=lambda s:(change[s]>=0,s=="BIL",s)):
                book.trade(s,change[s],p[s],d)
        if d==dates[-1]:
            for s,q in book.positions.copy().items():
                book.trade(s,-q,marks[s],d)
        path[d]=book.nav(marks)
    return pd.Series(path),book.trades
