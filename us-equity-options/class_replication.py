"""Cross-sectional replication, sensitivity and paired interval for class switching."""
from concurrent.futures import ThreadPoolExecutor
import numpy as np
import pandas as pd

from share_classes import PAIRS, OUT, history, pair_returns, basket
from quant_research import paired_interval

# CWEN-A's converted/delisted series is unavailable from the same vendor.
NEW = [("UA","UAA"),("FOX","FOXA"),("MOG-A","MOG-B")]


def compound(series):
    return np.expm1(np.log1p(series).mean()*252)


def main():
    all_pairs = PAIRS+NEW
    syms = [s for pair in all_pairs for s in pair]
    with ThreadPoolExecutor(max_workers=4) as pool:
        data = dict(zip(syms,pool.map(history,syms)))
    results,liquidities = [],[]
    for a,b in all_pairs:
        for s in [a,b]:
            adv=(data[s].volume*data[s].close).rolling(60).mean().loc["2020":]
            liquidities.append(dict(issuer=a,ticker=s,adv_median=adv.median(),adv_p10=adv.quantile(.1)))
    for universe,pairs in [("initial",PAIRS),("replication",NEW)]:
        for lookback,bound,fee,execution in [(60,.005,.001,"open"),(60,.005,.0025,"open"),
                (60,.005,.001,"close"),(40,.005,.001,"open"),(90,.005,.001,"open"),
                (60,.003,.001,"open"),(60,.007,.001,"open")]:
            target,control={},{}
            for a,b in pairs:
                r,_=pair_returns(data[a],data[b],fee,execution,lookback,bound)
                target[a],control[a]=r.switch,r.both
            left=pd.DataFrame(target).dropna()
            right=pd.DataFrame(control).loc[left.index]
            for subset in ["all"]+[p[0] for p in pairs]:
                cols=left.columns if subset=="all" else left.columns.drop(subset)
                strategy,passive=basket(left[cols],fee),basket(right[cols],fee)
                if universe=="replication" and subset=="all" and (lookback,bound,fee,execution)==(60,.005,.001,"open"):
                    pd.DataFrame({"switch":strategy,"both":passive}).to_csv(OUT/"class_replication_daily.csv")
                for stage,lo,hi in [("validation","2018" if universe=="initial" else "2020","2022"),("late","2023","2026-10")]:
                    ix=strategy.loc[lo:hi].index
                    results.append(dict(universe=universe,omit=subset,window=lookback,floor=bound,fee=fee,
                                        execution=execution,stage=stage,cagr=compound(strategy.loc[ix]),
                                        passive=compound(passive.loc[ix]),edge=compound(strategy.loc[ix])-compound(passive.loc[ix])))
            if (lookback,bound,fee,execution)==(60,.005,.001,"open"):
                comp=pd.DataFrame({"switch":basket(left,fee),"both":basket(right,fee)}).loc["2018" if universe=="initial" else "2020":]
                mon=(1+comp).groupby(comp.index.to_period("M")).prod()-1
                print(universe,"paired CI",paired_interval(mon.switch,mon.both))
                print(universe,"issuer edges", {c:round(compound(left[c].loc[comp.index])-compound(right[c].loc[comp.index]),4) for c in left})
    report=pd.DataFrame(results)
    report.to_csv(OUT/"class_replication.csv",index=False)
    liquidity=pd.DataFrame(liquidities)
    liquidity.to_csv(OUT/"class_liquidity.csv",index=False)
    print(liquidity.round().to_string(index=False))
    print(report.query("omit=='all'").pivot(index=["universe","window","floor","fee","execution"],columns="stage",values="edge").round(4))
    print("Leave one out min/max",report.query("omit!='all' and window==60 and floor==0.005 and fee==0.001 and execution=='open'").groupby(["universe","stage"]).edge.agg(["min","max"]))


if __name__=="__main__":
    main()
