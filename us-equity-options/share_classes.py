"""Long-only same-issuer relative-value test, no price-ratio fit on future data."""
from concurrent.futures import ThreadPoolExecutor
import numpy as np
import pandas as pd
import requests

from etf_search import OUT, get_data, stats

PAIRS = [("GOOG","GOOGL"),("HEI","HEI-A"),("LEN","LEN-B"),("BF-B","BF-A"),("NWSA","NWS")]


def history(symbol):
    path = OUT / f"ohlc_{symbol}.csv"
    if not path.exists():
        url = f"https://query1.finance.yahoo.com/v8/finance/chart/{symbol}"
        r = requests.get(url, params=dict(period1=1356998400,period2=1793491200,interval="1d"),
                         headers={"User-Agent":"Mozilla/5.0"},timeout=45)
        r.raise_for_status()
        c = r.json()["chart"]["result"][0]
        index = pd.to_datetime(c["timestamp"],unit="s",utc=True).tz_convert("America/New_York").tz_localize(None).normalize()
        bars = pd.DataFrame(c["indicators"]["quote"][0],index=index)
        bars["adj"] = c["indicators"]["adjclose"][0]["adjclose"]
        bars.to_csv(path)
    return pd.read_csv(path,index_col=0,parse_dates=True).loc[:"2026-10-30"]


def pair_returns(a, b, fee, execution, lookback=60, floor=.005):
    join = pd.concat([a,b],axis=1,keys=["a","b"]).loc["2015":]
    join = join.loc[join.dropna().index[0]:]
    assert join.index.is_unique and join.loc["2017":].notna().all().all()
    close = join.xs("close",axis=1,level=1)
    adj = join.xs("adj",axis=1,level=1)
    op = join.xs("open",axis=1,level=1) * adj / close
    spread = np.log(close.a/close.b)
    prev = spread.shift().rolling(lookback)
    dev = spread-prev.mean()
    band = prev.std().clip(lower=floor)
    instruction = pd.Series(np.nan,index=spread.index)
    instruction.loc[dev < -band] = 1.
    instruction.loc[dev > band] = 0.
    liquidity = (join.xs("volume",axis=1,level=1)*close).rolling(60).mean()
    # Benchmark updates monthly; both controls drift between orders.
    month_end = spread.groupby(spread.index.to_period("M")).tail(1).index
    controls = pd.DataFrame(index=spread.index)
    controls["switch"] = instruction
    controls.loc[month_end, "both"] = .5
    controls.loc[month_end,"liquid"] = (liquidity.a > liquidity.b).loc[month_end].astype(float)
    controls["first"] = np.nan
    controls["second"] = np.nan
    orders = controls.shift()
    first_day = orders.loc["2017":].index[0]
    first_day = max(first_day, join.index[1])
    start_weights = np.array([.5,.5,.5,1.,0.])
    fill = op if execution=="open" else adj
    before = (fill / adj.shift()).loc[first_day:]
    after = (adj / fill).loc[first_day:]
    result, count = [], []
    weights = start_weights.copy()
    for pre,post,order in zip(before.to_numpy(),after.to_numpy(),orders.loc[first_day:].to_numpy()):
        gross = weights*pre[0]+(1-weights)*pre[1]
        drift = weights*pre[0]/gross
        tgt = np.where(np.isfinite(order),order,drift)
        turnover = np.abs(tgt-drift)*2
        intraday = tgt*post[0]+(1-tgt)*post[1]
        result.append(gross*(1-fee*turnover)*intraday-1)
        count.append(turnover[0])
        weights = tgt*post[0]/intraday
    df = pd.DataFrame(result,index=before.index,columns=controls.columns)
    return df, pd.Series(count,index=df.index)


def basket(legs,fee):
    # Reset issuer sleeves to equal at each month-end close, including drift costs.
    weights = np.full(legs.shape[1],1/legs.shape[1])
    closing = set(legs.groupby(legs.index.to_period("M")).tail(1).index)
    result = []
    for day,returns in zip(legs.index,legs.to_numpy()):
        pos = weights*(1+returns)
        gross = pos.sum()
        weights = pos/gross
        if day in closing:
            gross *= 1-fee*np.abs(weights-1/len(weights)).sum()
            weights[:] = 1/len(weights)
        result.append(gross-1)
    return pd.Series(result,index=legs.index)


def main():
    syms = [s for pair in PAIRS for s in pair]
    with ThreadPoolExecutor(max_workers=4) as pool:
        data = dict(zip(syms,pool.map(history,syms)))
    cash = get_data().BIL.pct_change()
    rows = []
    for execution,fee in [("open",.0005),("open",.001),("close",.001),("open",.0025)]:
        pairs, counts = {}, {}
        for a,b in PAIRS:
            pairs[a],counts[a] = pair_returns(data[a],data[b],fee,execution)
        combined = {k:basket(pd.concat([r[k] for r in pairs.values()],axis=1),fee) for k in pairs[a]}
        combined["SPY"] = get_data().SPY.pct_change().reindex(combined["both"].index)
        daily = pd.DataFrame(combined)
        daily.to_csv(OUT/f"class_daily_{execution}_{int(fee*10000)}bp.csv")
        for period,lo,hi in [("validation","2018","2022"),("late","2023","2026-10")]:
            for issuer,frame in {**pairs,"basket":daily}.items():
                for k,rets in frame.loc[lo:hi].items():
                    rows.append(dict(period=period,execution=execution,fee=fee,issuer=issuer,strategy=k,**stats(rets,cash)))
            if execution=="open" and fee==.001:
                print(period,"switch counts", {k:round(v.loc[lo:hi].sum()/2) for k,v in counts.items()})
    report = pd.DataFrame(rows).set_index(["execution","fee","issuer","period","strategy"]).sort_index()
    report.to_csv(OUT/"class_summary.csv")
    for ex,fee in [("open",.001),("close",.001),("open",.0025)]:
        print(ex,fee,report.loc[(ex,fee,"basket")].round(4).to_string())
    sample = report.loc[("open",.001)].CAGR.unstack("strategy")
    print("Per issuer edge", (sample.switch-sample.both).unstack("period").round(4))


if __name__ == "__main__":
    main()
