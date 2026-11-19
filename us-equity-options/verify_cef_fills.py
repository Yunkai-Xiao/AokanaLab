"""Independently reconcile the saved integer fill ledgers against daily NAVs."""
import numpy as np
import pandas as pd

from etf_search import OUT


def verify():
    daily=pd.read_csv(OUT/"cef_trade_check_daily.csv",index_col=0,parse_dates=True)
    fills=pd.read_csv(OUT/"cef_trade_check_fills.csv",parse_dates=["date"])
    cash=pd.read_csv(OUT/"tradecheck_BIL.csv",index_col=0,parse_dates=True).adj.pct_change()
    for key,events in fills.groupby("book"):
        ret=daily[key].dropna()
        syms=sorted(events.symbol.unique())
        bars={s:pd.read_csv(OUT/f"tradecheck_{s}.csv",index_col=0,parse_dates=True) for s in syms}
        prices=pd.DataFrame({s:b.close for s,b in bars.items()})
        total=pd.DataFrame({s:b.adj for s,b in bars.items()})
        div=prices*(total/total.shift()/(prices/prices.shift())-1)
        div=div.where(div.abs()>.0001,0)
        shares=events.pivot_table(index="date",columns="symbol",values="signed_shares",aggfunc="sum").reindex(index=ret.index,columns=syms).fillna(0)
        actual=events.assign(dollars=events.reference_price*events.signed_shares).groupby("date").dollars.sum().reindex(ret.index,fill_value=0)
        px=prices.loc[ret.index]
        assert np.allclose(actual,(shares*px).sum(axis=1))
        before=shares.cumsum().shift().fillna(0)
        income=(before*div.loc[ret.index]).sum(axis=1)
        payout=pd.Series(0.,index=ret.index)
        for day,amount in income[income.ne(0)].items():
            j=ret.index.searchsorted(day+pd.Timedelta(days=30))
            if j<len(payout):
                payout.iloc[j]+=amount
        fees=(shares.abs()*px).sum(axis=1)*.0025
        flow=payout-fees-actual
        growth=(1+cash.loc[ret.index]).cumprod()
        balance=growth*(10000+(flow/growth).cumsum())
        reconstructed=balance+(shares.cumsum()*px).sum(axis=1)+(income-payout).cumsum()
        expected=(1+ret).cumprod()*10000
        assert (reconstructed-expected).abs().max()<.0001, key
    print(f"Reconciled {fills.book.nunique()} account paths, {len(fills)} fills to within $0.0001 per day.")


if __name__=="__main__":
    verify()
