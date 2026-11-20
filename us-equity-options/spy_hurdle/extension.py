from concurrent.futures import ThreadPoolExecutor
import pandas as pd
from account import Tape,metrics
from data import SYMS,OUT,bars
from equities import plans,run_stock
from fundamentals import quality_plans


def main():
    with ThreadPoolExecutor(max_workers=4) as pool:
        list(pool.map(lambda s:bars(s,True),SYMS))
    tape=Tape(extended=True)
    lo,hi="2025-12-01","2026-10-30"
    rules=plans(tape)
    rules.update(quality_plans(tape))
    rows,paths,logs=[],{},[]
    for rule in [*rules,"SPY","QQQ"]:
        for stress in [False,True]:
            if rule in rules:
                path,ledger=run_stock(tape,rules[rule],lo,hi,stress)
                logs.extend([(rule,stress,*r) for r in ledger])
            else:
                a=tape.c["adj"][rule]
                path=100000*a.loc[lo:hi]/a.loc[:"2025-11-28"].iloc[-1]
            cagr,dd=metrics(path)
            rows.append((rule,stress,path.iloc[-1]/100000-1,dd,cagr))
            paths[f"{rule}_{stress}"]=path
    report=pd.DataFrame(rows,columns=["rule","stress","total_return","max_drawdown","CAGR"])
    report.to_csv(OUT/"extension.csv",index=False)
    pd.DataFrame(paths).to_csv(OUT/"extension_curves.csv")
    pd.DataFrame(logs,columns=["rule","stress","date","symbol","units","reference","cost","observed_halfspread"]).to_csv(OUT/"extension_fills.csv",index=False)
    print(report.query("stress").round(4).to_string(index=False))


if __name__=="__main__":
    main()
