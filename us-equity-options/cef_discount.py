"""Buy an unusually large NAV discount within pre-specified CEF families."""
import numpy as np
import pandas as pd

from share_classes import history
from etf_search import OUT, get_data, stats
from quant_research import paired_interval

GROUPS = {"Flaherty":["FFC","FLC","DFP","PFD","PFO"],
          "Hancock":["HPI","HPF","HPS"], "Eaton":["ETB","ETV","EOI","EOS"]}
NAMES = sum(GROUPS.values(),[])


def inputs():
    tables={s:history(s) for s in NAMES}
    nav=pd.DataFrame({s:history("X"+s+"X").close for s in NAMES})
    close=pd.DataFrame({s:t.close for s,t in tables.items()})
    adj=pd.DataFrame({s:t.adj for s,t in tables.items()})
    volume=pd.DataFrame({s:t.close*t.volume for s,t in tables.items()})
    assert adj.loc["2014":].notna().all().all()
    premium=close/nav-1
    return adj,premium,volume


def targets(premium,window,delay,groups=None,start="2015"):
    groups=GROUPS if groups is None else groups
    score=(premium-premium.shift().rolling(window,min_periods=window-2).median()).shift(delay)
    week=score.groupby(score.index.to_period("W-FRI")).tail(1).loc[start:]
    selected={g:set() for g in groups}
    book=pd.DataFrame(0.,index=week.index,columns=sum(groups.values(),[]))
    for day,row in week.iterrows():
        for group,universe in groups.items():
            values=row[universe]
            if values.isna().any():
                if not selected[group]:
                    raise ValueError(f"Missing initial NAVs: {group}, {day}")
            else:
                ordered=values.sort_values(kind="stable").index
                n=len(universe)//2
                held=selected[group]
                if not held:
                    held.update(ordered[:n])
                else:
                    for name in ordered:
                        if name in held:
                            continue
                        worst=values.loc[sorted(held)].idxmax()
                        if values[worst]-values[name]>=.01:
                            held.remove(worst)
                            held.add(name)
            names=sorted(selected[group])
            book.loc[day,names]=1/(len(groups)*len(names))
    return book


def portfolio(adj,orders,fee):
    ret=adj.pct_change(fill_method=None).loc[orders.index[0]:]
    weights=np.zeros(adj.shape[1])
    pnl,turn,changes=[],[],[]
    for row,order in zip(ret.to_numpy(),orders.reindex(ret.index).to_numpy()):
        values=weights*(1+row)
        gross=1+weights@row
        weights=values/gross
        trade=np.zeros_like(weights)
        if np.isfinite(order[0]):
            trade=order-weights
            weights=order.copy()
        changed=np.abs(trade)
        pnl.append(gross*(1-changed.sum()*fee)-1)
        turn.append(changed.sum())
        changes.append(changed)
    return (pd.Series(pnl,index=ret.index),pd.Series(turn,index=ret.index),
            pd.DataFrame(changes,index=ret.index,columns=adj.columns))


def main():
    adj,premium,volume=inputs()
    p=get_data()
    cash=p.BIL.pct_change()
    adv=volume.shift().rolling(20).mean()
    reports=[]
    for window,delay in [(126,1),(126,2),(63,1),(252,1)]:
        schedule=targets(premium,window,delay)
        fixed=schedule.copy()
        for group,names in GROUPS.items():
            fixed[names]=1/(len(names)*len(GROUPS))
        for fee in [.001,.0025,.005]:
            daily={}
            for group,names in {"all":NAMES,**GROUPS}.items():
                for strat,book in [("rotate",schedule),("passive",fixed)]:
                    w=book[names].div(book[names].sum(axis=1),axis=0)
                    r,turn,changes=portfolio(adj[names],w,fee)
                    daily[group+"_"+strat]=r
                    for stage,lo,hi in [("early","2015","2017"),("validation","2018","2022"),("late","2023","2026-10")]:
                        sample=r.loc[lo:hi]
                        participation=(100000*changes.loc[sample.index]/adv.loc[sample.index,names]).max(axis=1)
                        reports.append(dict(window=window,delay=delay,fee=fee,group=group,strategy=strat,stage=stage,
                                            annual_dollars_traded_per_dollar=turn.loc[sample.index].mean()*252,
                                            max_adv_fraction_100k=participation.max(),**stats(sample,cash)))
            if window==126 and delay==1 and fee==.0025:
                schedule.to_csv(OUT/"cef_target_weights.csv")
                daily["SPY"]=p.SPY.pct_change()
                daily["PFF"]=history("PFF").adj.pct_change()
                daily["BIL"]=cash
                daily=pd.DataFrame(daily).dropna()
                daily.to_csv(OUT/"cef_daily.csv")
                mon=(1+daily.loc["2018":]).groupby(daily.loc["2018":].index.to_period("M")).prod()-1
                print("CAGR difference CI",paired_interval(mon.all_rotate,mon.all_passive))
    report=pd.DataFrame(reports)
    report.to_csv(OUT/"cef_summary.csv",index=False)
    t=report.query("window==126 and delay==1 and fee==0.0025 and stage!='early'")
    print(t[["group","stage","strategy","CAGR","DD","sharpe","annual_dollars_traded_per_dollar","max_adv_fraction_100k"]].round(4).to_string(index=False))
    pivot=report.query("group=='all' and stage!='early'").pivot(index=["window","delay","fee","stage"],columns="strategy",values="CAGR")
    print((pivot.rotate-pivot.passive).unstack("stage").round(4))


if __name__=="__main__":
    main()
