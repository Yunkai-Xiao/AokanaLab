import pandas as pd
from account import Tape,PERIODS,save
from equities import plans,run_stock
from calls import chains,run_call
from fundamentals import quality_plans
from protection import select_legs,run_hedge
from data import OUT


def main():
    tape=Tape()
    stock_plans=plans(tape)
    stock_plans.update(quality_plans(tape))
    contracts=chains(tape)
    protective=select_legs(tape)
    pd.DataFrame.from_dict(contracts[0],orient="index").to_csv(OUT/"call_selections.csv")
    results,records,diagnostics={ },[],[]
    for stage,(lo,hi) in PERIODS.items():
        prev=tape.calendar[tape.calendar.get_loc(pd.Timestamp(lo))-1]
        for stress in [False,True]:
            for rule in [*stock_plans,"call_fixed","call_vol","call_trend","collar","long_put","SPY","QQQ"]:
                key=(stage,stress,rule)
                if rule in stock_plans:
                    path,trades=run_stock(tape,stock_plans[rule],lo,hi,stress)
                elif rule.startswith("call"):
                    path,trades,issues=run_call(tape,contracts,lo,hi,stress,rule)
                    diagnostics.extend([(*key,*issue) for issue in issues])
                elif rule in ("collar","long_put"):
                    path,trades,issues=run_hedge(tape,protective,lo,hi,stress,rule=="collar")
                    diagnostics.extend([(*key,*issue) for issue in issues])
                else:
                    px=tape.c["adj"][rule]
                    path,trades=100000*px.loc[lo:hi]/px.at[prev],[]
                results[key]=path
                records.extend([(*key,*t) for t in trades])
    save(results,records)
    pd.DataFrame(diagnostics,columns=["stage","stress","rule","date","event","units"]).to_csv(OUT/"depth_events.csv",index=False)


if __name__=="__main__":
    main()
