"""Independent ledger-to-NAV replay for the decision-relevant candidates."""
import re
import numpy as np
import pandas as pd
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.ticker import PercentFormatter

from account import Tape,PERIODS
from calls import chains,adjusted_id
from data import OUT


def replay(tape,marks,fills,saved):
    held={}
    cash=100000.
    due={}
    residual=0.
    grouped={d:x for d,x in fills.groupby("date")}
    for d,published in saved.items():
        for k in list(due):
            if k<=d:
                cash+=due.pop(k)
        for s in list(held):
            n=held[s]
            if s in tape.c["close"]:
                held[s]=int(round(n*tape.c["split"].at[d,s]))
                date=d+pd.Timedelta(days=30)
                due[date]=due.get(date,0.)+held[s]*tape.c["distribution"].at[d,s]
            elif d==pd.Timestamp("2023-12-27") and n:
                held[adjusted_id(s)]=held.pop(s)
        if d in grouped:
            for row in grouped[d].itertuples():
                option=bool(re.fullmatch(r"QQQ\d{6}C\d{8}",row.symbol))
                mul=100 if option else 1
                cash-=row.units*row.px*mul+row.cost
                held[row.symbol]=held.get(row.symbol,0)+row.units
                assert held[row.symbol]>=0
                if option:
                    q=marks[row.symbol].loc[d]
                    assert abs(row.units)<=(q.ask_size if row.units>0 else q.bid_size)
                    assert row.px>=q.ask-1e-8 if row.units>0 else row.px<=q.bid+1e-8
        nav=cash+sum(due.values())
        for s,n in held.items():
            if not n:continue
            if s in tape.c["close"]:nav+=n*tape.c["close"].at[d,s]
            else:
                q=marks[s].loc[d] if d in marks[s].index else None
                bid=q.bid if q is not None and 0<q.bid<=q.ask else max(0,tape.c["close"].QQQ.at[d]-int(s[-8:])/1000)
                nav+=n*100*bid
        residual=max(residual,abs(nav-published))
    assert residual<.0001 and all(n==0 for n in held.values()),residual
    return residual


def main():
    t=Tape()
    _,marks=chains(t)
    fills=pd.read_csv(OUT/"fills.csv",parse_dates=["date"]).rename(columns={"reference_or_fill":"px"})
    curves=pd.read_csv(OUT/"equity_curves.csv",index_col=0,parse_dates=True)
    count=0
    for stage in PERIODS:
        for stress in (False,True):
            for rule in ["profit_growth_trend","equal_stocks","call_fixed"]:
                tx=fills[(fills.stage==stage)&(fills.stress==stress)&(fills.rule==rule)]
                replay(t,marks,tx,curves[f"{stage}|{stress}|{rule}"].dropna())
                count+=1
    t=Tape(extended=True)
    extra=pd.read_csv(OUT/"extension_curves.csv",index_col=0,parse_dates=True)
    extra_tx=pd.read_csv(OUT/"extension_fills.csv",parse_dates=["date"]).rename(columns={"reference":"px"})
    for stress in (False,True):
        for rule in ["profit_growth_trend","equal_stocks"]:
            tx=extra_tx[(extra_tx.rule==rule)&(extra_tx.stress==stress)]
            replay(t,{},tx,extra[f"{rule}_{stress}"])
            count+=1
    r=pd.read_csv(OUT/"results.csv")
    b=r.query("rule=='SPY'")[["stage","stress","CAGR","max_drawdown"]]
    joined=r.merge(b,on=["stage","stress"],suffixes=("","_SPY"))
    joined["passes"]=(joined.CAGR>joined.CAGR_SPY)&(joined.max_drawdown>=joined.max_drawdown_SPY)
    joined.to_csv(OUT/"hurdle_audit.csv",index=False)
    fig,axes=plt.subplots(1,2,figsize=(10,4.3),layout="constrained")
    for ax,x,title in [(axes[0],curves,"2023 to Nov 2025"),(axes[1],extra,"Dec 2025 to Oct 2026")]:
        for s,label,color in [("profit_growth_trend","Stock selection","#0677a6"),("equal_stocks","Equal-weight stocks","#548744"),
                              ("call_fixed","QQQ calls","#ac631f"),("SPY","SPY","#32383f")]:
            k=f"test|True|{s}" if ax==axes[0] else f"{s}_True"
            if k in x:ax.plot(x[k].dropna()/100000-1,label=label,color=color,lw=1.25)
        ax.yaxis.set_major_formatter(PercentFormatter(1));ax.set_title(title)
        ax.grid(alpha=.2);ax.tick_params(axis="x",rotation=25)
    axes[0].legend(fontsize=8)
    fig.savefig(OUT/"held_out.png",dpi=150)
    print(f"Reconciled {count} paths against fills and daily marks to USD 0.0001.")
    print("Stress passes in both earlier blocks:",sorted(set(joined.query("stage=='validation' and stress and passes").rule)&set(joined.query("stage=='test' and stress and passes").rule)))
    print("Fresh equity double passes:",sum((extra.iloc[-1]>extra["SPY_True"].iloc[-1]) & ((extra/extra.cummax().clip(lower=100000)-1).min()>=(extra.SPY_True/extra.SPY_True.cummax().clip(lower=100000)-1).min())))


if __name__=="__main__":
    main()
