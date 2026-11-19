"""Ablate each fund and compare the observed discount to peer-price reversal."""
import pandas as pd
import numpy as np

from cef_trade_check import bars, backtest, sponsor
from cef_discount import GROUPS, targets
from etf_search import OUT, stats


def main():
    universe=GROUPS["Flaherty"]
    quotes={s:bars(s) for s in universe}
    tape={k:pd.DataFrame({s:data[k] for s,data in quotes.items()})
          for k in ["open","close","adj","volume"]}
    close=tape["close"]
    volume=close*tape["volume"]
    tape["capacity"]=np.minimum(volume,volume.shift().rolling(20).mean())*.01
    adj=tape["adj"]
    div=close*(adj.div(adj.shift())/close.div(close.shift())-1)
    tape["distributions"]=div.where(div.abs()>.0001,0)
    nav=pd.DataFrame({s:sponsor(s).NAV for s in universe}).reindex(close.index).ffill()
    rf=bars("BIL").adj.pct_change()
    results=[]
    for lo,hi in [("2018","2022"),("2023","2026-10")]:
        for omit in ["none"]+universe:
            names=[s for s in universe if s!=omit]
            group={"family":names}
            w=targets(close[names]/nav[names]-1,126,1,group,"2015")
            relative=(1+adj[names].pct_change(fill_method=None).mean(axis=1)).cumprod()
            ratio=adj[names].div(adj[names].loc["2014"].iloc[-1]).div(relative/relative.loc["2014"].iloc[-1],axis=0)
            price_only=targets(ratio-1,126,1,group,"2015")
            for rule,book in [("rotate",w),("passive",w*0+1/len(names)),("relative_price",price_only)]:
                r,_=backtest(tape,book,rf,lo,hi,"close",10000,.0025,1.)
                results.append(dict(start=lo,omit=omit,rule=rule,**stats(r,rf)))
    pd.DataFrame(results).to_csv(OUT/"cef_leave_one_out.csv",index=False)


if __name__=="__main__":
    main()
