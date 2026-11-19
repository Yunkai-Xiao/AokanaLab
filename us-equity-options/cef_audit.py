"""Repeat quote-source, timing, capacity, NAV freshness and baseline checks."""
from io import StringIO
import numpy as np
import pandas as pd
import requests
from bs4 import BeautifulSoup
from cef_execution import extended,execute
from cef_discount import GROUPS,targets
from etf_search import OUT,get_data,stats


def sponsor(s):
    path=OUT/f"sponsor_{s}.csv"
    if not path.exists():
        r=requests.get(f"https://www.preferredincome.com/{s.lower()}-prices/",timeout=30)
        r.raise_for_status()
        text=BeautifulSoup(r.content,"html.parser").find("pre",id="data").get_text()
        pd.read_csv(StringIO(text.strip()),skipinitialspace=True).to_csv(path,index=False)
    return pd.read_csv(path,index_col="Date",parse_dates=True).sort_index()


def main():
    names=GROUPS["Flaherty"]
    funds={s:extended(s) for s in names}
    close=pd.DataFrame({s:f.close for s,f in funds.items()})
    adj=pd.DataFrame({s:f.adj for s,f in funds.items()})
    vols=pd.DataFrame({s:f.close*f.volume for s,f in funds.items()})
    published={s:sponsor(s) for s in names}
    nav=pd.DataFrame({s:extended("X"+s+"X").close for s in names})
    raw=close/nav-1
    official_nav=pd.DataFrame({s:f.NAV for s,f in published.items()}).reindex(close.index).ffill()
    paired=pd.DataFrame({s:f["Market Price"]/f.NAV-1 for s,f in published.items()}).reindex(close.index).ffill()
    srcs={"vendor":raw,"sponsor_nav":close/official_nav-1,"sponsor_paired":paired}
    div=close*(adj.div(adj.shift())/close.div(close.shift())-1)
    cap=np.minimum(vols,vols.shift().rolling(20).mean())*.01
    assets=get_data()
    rf=assets.BIL.pct_change()
    rows=[]
    dailies={}
    for stage,lo,hi in [("crisis","2008","2012"),("validation","2018","2022"),
                         ("late","2023","2026-10"),("continuous","2015","2026-10")]:
        tickers=[s for s in names if stage!="crisis" or s!="DFP"]
        px=close[tickers].loc[lo:hi]
        for source,premium in srcs.items():
            start="2007" if stage=="crisis" else "2014-06"
            groups={"Flaherty":tickers}
            book=targets(premium[tickers],126,1,groups,start)
            # Recompute an earlier prefix exclusively from its historical inputs.
            cut=book.index[len(book)//2]
            prefix=targets(premium.loc[:cut,tickers],126,1,groups,start)
            pd.testing.assert_frame_equal(prefix,book.loc[:cut])
            for sleeve in [1.,.25]:
                for label,w in [("rotate",book),("passive",book*0+1/len(tickers))]:
                    # Portfolio budget is reset on each weekly instruction, bills proxy the cash return.
                    daily,log=execute(px,div[tickers].loc[px.index],cap[tickers].loc[px.index],
                                      w*sleeve,rf.loc[px.index],10000,.0025)
                    rows.append(dict(stage=stage,source=source,sleeve=sleeve,strategy=label,**stats(daily,rf)))
                    dailies[f"{stage}_{source}_{sleeve}_{label}"]=daily
        for sym in ["SPY","BIL"]:
            ret=assets[sym].pct_change().loc[px.index]
            rows.append(dict(stage=stage,source="benchmark",sleeve=1,strategy=sym,**stats(ret,rf)))
    results=pd.DataFrame(rows)
    results.to_csv(OUT/"cef_audit.csv",index=False)
    pd.DataFrame(dailies).to_csv(OUT/"cef_audited_daily.csv")
    print(results.query("sleeve==1 and source!='benchmark'").pivot(index=["source","stage"],columns="strategy",values="CAGR").round(4))
    print(results.query("source=='vendor' and sleeve==0.25 or source=='benchmark'").round(4).to_string(index=False))
    f=published["FFC"]
    assert np.allclose(f.loc["2025-11-28",["Market Price","NAV"]],[16.67,17.63],atol=.001)
    print("Daily filings vs vendor checks by year 2021–25")
    for s,f in published.items():
        a=f.loc["2021":"2025"].join(close[s].rename("p")).join(nav[s].rename("n")).dropna()
        print(s,len(a),np.mean((a.n-a.NAV).abs()<=.011),np.mean((a.p-a["Market Price"]).abs()<=.011))


if __name__=="__main__":
    main()
