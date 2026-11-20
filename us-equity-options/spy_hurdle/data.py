from concurrent.futures import ThreadPoolExecutor
from io import BytesIO
from pathlib import Path
import re
from zipfile import ZipFile

import numpy as np
import pandas as pd
import requests
from bs4 import BeautifulSoup

OUT = Path(__file__).resolve().parent
DATA = OUT / "data"
DATA.mkdir(exist_ok=True)
STOCKS = "AAPL MSFT AMZN GOOGL META GILD INTC CSCO CMCSA AMGN".split()
SYMS = STOCKS + ["QQQ", "BIL", "SPY"]
END = "2025-11-28"
VIRTU = "https://www.virtu.com/about/transparency/rule-605-and-606-reporting/"


def bars(s,extended=False):
    path = DATA / (f"extended_{s}.csv" if extended else f"{s}.csv")
    if not path.exists():
        url = f"https://query1.finance.yahoo.com/v8/finance/chart/{s}"
        response = requests.get(url, params=dict(period1=1388534400,period2=1795132800,
                                interval="1d",events="div,splits"),headers={"User-Agent":"Mozilla/5.0"},timeout=30)
        response.raise_for_status()
        c = response.json()["chart"]["result"][0]
        def date(ts):
            return pd.to_datetime(ts,unit="s",utc=True).tz_convert("America/New_York").tz_localize(None).normalize()
        f = pd.DataFrame(c["indicators"]["quote"][0],index=date(c["timestamp"]))
        f["adj"] = c["indicators"]["adjclose"][0]["adjclose"]
        f["split"] = 1.
        for e in c.get("events",{}).get("splits",{}).values():
            f.loc[date(e["date"]),"split"] = e["numerator"]/e["denominator"]
        unadjust = f.split.iloc[::-1].cumprod().iloc[::-1]/f.split
        for col in ["open","close"]:
            f[col] *= unadjust
        # Implied cash distribution also captures economic value of spin-offs
        # reflected in the adjusted total-return series.
        f["distribution"] = f.close.shift()/f.split*f.adj.div(f.adj.shift())-f.close
        f.loc[f.distribution.abs()<.0005,"distribution"] = 0
        cutoff="2026-10-30" if extended else END
        f.loc[:cutoff,["open","close","adj","split","distribution"]].to_csv(path)
    return pd.read_csv(path,index_col=0,parse_dates=True)


def parse_report(item):
    period,url = item
    r = requests.get(url,timeout=40)
    r.raise_for_status()
    rows=[]
    with ZipFile(BytesIO(r.content)) as archive:
        for filename in archive.namelist():
            if filename.startswith("__") or filename.lower().endswith((".pdf","/")):
                continue
            with archive.open(filename) as handle:
                for line in handle:
                    cells=line.rstrip().split(b"|")
                    if len(cells)<18 or cells[4:6]!=[b"11",b"21"]:
                        continue
                    ticker=cells[3].decode().strip()
                    if ticker=="FB":
                        ticker="META"
                    if ticker in SYMS:
                        n=int(cells[9])+int(cells[10])
                        if n>0:
                            rows.append((period,ticker,n,float(cells[17]),url))
    return rows


def spreads(extended=False):
    path=DATA/("extended_spreads.csv" if extended else "effective_spreads.csv")
    if not path.exists():
        page=requests.get(VIRTU,timeout=25)
        page.raise_for_status()
        doc=BeautifulSoup(page.content,"html.parser")
        links={}
        for a in doc.select("a[href]"):
            label=a.get_text(strip=True).split(" (")[0]
            if not re.fullmatch(r"[A-Za-z]+ 20\d\d",label) or not a["href"].endswith(".zip"):
                continue
            p=pd.Period(label,freq="M")
            if "2020-01"<=str(p)<=("2026-07" if extended else "2025-11"):
                links[str(p)]=a["href"]
        with ThreadPoolExecutor(max_workers=5) as pool:
            rows=[row for chunk in pool.map(parse_report,sorted(links.items())) for row in chunk]
        df=pd.DataFrame(rows,columns=["month","symbol","shares","effective","source"])
        df["weighted"]=df.shares*df.effective
        df=df.groupby(["month","symbol"]).agg(shares=("shares","sum"),weighted=("weighted","sum"),source=("source","first")).reset_index()
        df["halfspread_usd"]=df.weighted/df.shares/2
        df.drop(columns="weighted").to_csv(path,index=False)
    df=pd.read_csv(path)
    if "2020-03" not in set(df.month):
        url="https://virtu-www.s3.us-east-1.amazonaws.com/uploads/documents/TVIRTU202003.zip"
        add=pd.DataFrame(parse_report(("2020-03",url)),columns=["month","symbol","shares","effective","source"])
        add["weighted"]=add.shares*add.effective
        add=add.groupby(["month","symbol","source"],as_index=False)[["shares","weighted"]].sum()
        add["halfspread_usd"]=add.weighted/add.shares/2
        df=pd.concat([df,add.drop(columns="weighted")]).sort_values(["month","symbol"])
        df.to_csv(path,index=False)
    if extended and "2026-09" not in set(df.month):
        batches=[]
        for month in ("2026-08","2026-09"):
            url=f"https://virtu-www.s3.us-east-1.amazonaws.com/uploads/documents/NITE{month.replace('-','')}.zip"
            response=requests.get(url,timeout=45)
            response.raise_for_status()
            with ZipFile(BytesIO(response.content)) as archive:
                name=next(n for n in archive.namelist() if n.endswith(".txt"))
                fields=["Symbol","OrderType","LotSizeFlag","CvrdOrderExctdQty","CvrdOrderExctdAwayQty","AvgEffctvSprd"]
                raw=pd.read_csv(archive.open(name),sep="|",usecols=fields)
            subset=raw[raw.Symbol.isin(SYMS)&raw.OrderType.eq("MXXNN")&
                       raw.LotSizeFlag.isin(["ROUND","ODD"])&raw.AvgEffctvSprd.notna()].copy()
            subset["shares"]=subset.CvrdOrderExctdQty+subset.CvrdOrderExctdAwayQty
            subset["weighted"]=subset.shares*subset.AvgEffctvSprd
            add=subset.groupby("Symbol",as_index=False)[["shares","weighted"]].sum().rename(columns={"Symbol":"symbol"})
            add["halfspread_usd"]=add.weighted/add.shares/2
            batches.append(add.drop(columns="weighted").assign(month=month,source=url))
        df=pd.concat([df,*batches]).sort_values(["month","symbol"])
        df.to_csv(path,index=False)
    return df.set_index(["month","symbol"]).halfspread_usd


if __name__=="__main__":
    with ThreadPoolExecutor(max_workers=4) as pool:
        list(pool.map(bars,SYMS))
    costs=spreads()
    print("Rule 605 monthly stock observations",len(costs),"months",costs.index.get_level_values(0).nunique())
