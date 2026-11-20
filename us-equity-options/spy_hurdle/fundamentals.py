from concurrent.futures import ThreadPoolExecutor
from datetime import date
import requests
import pandas as pd
import numpy as np
from data import DATA,OUT,STOCKS

CIK=dict(AAPL=320193,MSFT=789019,AMZN=1018724,GOOGL=1652044,META=1326801,GILD=882095,
         INTC=50863,CSCO=858877,CMCSA=1166691,AMGN=318154)
TAGS={"sales":["RevenueFromContractWithCustomerExcludingAssessedTax","SalesRevenueNet","Revenues",
                "SalesRevenueGoodsNet"],"op":["OperatingIncomeLoss"],"assets":["Assets"]}


def statements(s):
    path=DATA/f"filed_{s}.csv"
    if not path.exists():
        url=f"https://data.sec.gov/api/xbrl/companyfacts/CIK{CIK[s]:010d}.json"
        r=requests.get(url,headers={"User-Agent":"AokanaLab historical financial research"},timeout=35)
        r.raise_for_status()
        gaap=r.json()["facts"]["us-gaap"]
        rows=[]
        for field,tags in TAGS.items():
            for priority,tag in enumerate(tags):
                for x in gaap.get(tag,{}).get("units",{}).get("USD",[]):
                    if x["form"] not in ("10-K","10-K/A") or x["end"]<"2009":continue
                    if field!="assets":
                        length=(date.fromisoformat(x["end"])-date.fromisoformat(x["start"])).days
                        if not 345<=length<=380:continue
                    rows.append((field,x["end"],x["filed"],priority,x["val"],x["accn"],tag))
        pd.DataFrame(rows,columns=["field","end","filed","priority","value","accession","tag"]).drop_duplicates().to_csv(path,index=False)
    return pd.read_csv(path,parse_dates=["end","filed"])


def factors(f,d):
    known=f.loc[f.filed.lt(d)].sort_values(["filed","priority"],ascending=[False,True])
    annual=known.drop_duplicates(["field","end"]).pivot(index="end",columns="field",values="value").sort_index()
    complete=annual.dropna()
    if complete.empty:return None
    end=complete.index[-1]
    if (d-end).days>520:return None
    old=annual.loc[((end-annual.index).days>=1050)&((end-annual.index).days<=1140),"sales"].dropna()
    if old.empty:return None
    last=complete.iloc[-1]
    return last.op/last.assets,(last.sales/old.iloc[-1])**(1/3)-1,end


def quality_plans(tape):
    with ThreadPoolExecutor(max_workers=3) as pool:
        filings=dict(zip(STOCKS,pool.map(statements,STOCKS)))
    adj=tape.c["adj"][STOCKS]
    returns=adj.pct_change()
    ends=adj.groupby(adj.index.to_period("Q")).tail(1).index
    plans={k:{} for k in ["profit_growth","profit_growth_vol"]}
    audit=[]
    for d in ends[ends>="2018"]:
        i=adj.index.get_loc(d)+1
        if i==len(adj):continue
        rows={s:v for s,f in filings.items() if (v:=factors(f,d)) is not None}
        cross=pd.DataFrame(rows,index=["op_roa","sales_growth","fy_end"]).T
        cross["rank"]=cross[["op_roa","sales_growth"]].astype(float).rank().mean(axis=1)
        selected=cross.sort_values(["rank","op_roa"],ascending=False).head(4).index
        assert len(selected)==4
        vol=returns[selected].loc[:d].tail(63).mean(axis=1).std()*np.sqrt(252)
        plans["profit_growth"][adj.index[i]]={s:.25 for s in selected}
        plans["profit_growth_vol"][adj.index[i]]={s:.25*min(1,.18/vol) for s in selected}
        audit.extend([(d,s,*cross.loc[s],s in selected) for s in cross.index])
    pd.DataFrame(audit,columns=["signal","symbol","op_roa","growth","fiscal_end","score","selected"]).to_csv(OUT/"fundamental_ranks.csv",index=False)
    trend=adj>adj.rolling(200).mean()
    plans["profit_growth_trend"]={}
    previous={}
    for d in adj.groupby(adj.index.to_period("M")).tail(1).loc["2018":].index:
        i=adj.index.get_loc(d)+1
        if i==len(adj):continue
        tomorrow=adj.index[i]
        previous=plans["profit_growth"].get(tomorrow,previous)
        if previous:
            plans["profit_growth_trend"][tomorrow]={s:.25 for s in previous if trend.at[d,s]}
    return plans
