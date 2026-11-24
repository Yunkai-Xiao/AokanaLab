"""Backtest cash equity trades on the signal dates in the sibling LEAPS study."""
import duckdb
import exchange_calendars as xcals
import numpy as np
import pandas as pd
import yfinance as yf

from rebound import BUCKETS, CACHE, OUT, SYMBOLS, cached

STOP = pd.Timestamp("2026-10-23")
BUDGET, FEE = 10_000, 1
COST_BPS = (5, 10, 25)


def dividends_and_prices(symbol):
    path = CACHE / f"{symbol}_stock_actions.csv"
    if not path.exists():
        try:
            data = yf.Ticker(symbol).history(start="2021-12-30", end="2026-10-24",
                                             actions=True, auto_adjust=False, raise_errors=True)
        except Exception as exc:
            raise RuntimeError(f"Missing daily data for {symbol}") from exc
        data.index = data.index.tz_localize(None)
        data.to_csv(path)
    daily = pd.read_csv(path, index_col=0, parse_dates=True)
    assert daily.index[-1] == STOP and not daily["Stock Splits"].any()
    assert daily[["Open", "High", "Low", "Close", "Dividends"]].notna().all().all()
    return daily


def cash_return(buy, sell, dividends, bps):
    cost = bps / 10_000
    shares = int((BUDGET-FEE) // (buy*(1+cost)))
    debit = shares*buy*(1+cost)+FEE
    credit = shares*(sell*(1-cost)+dividends)-FEE
    return credit/debit-1


def stock_events(symbol, events, con, cal):
    daily = dividends_and_prices(symbol)
    divs = daily.Dividends.cumsum()
    path = cached(f"{symbol}_stock.parquet", f"stocks/1m/{symbol[0]}/{symbol}.parquet")
    bars = con.execute("""
        select ts::timestamp as stamp, q.open, q.high, q.low from read_parquet(?) q
        join sessions s on q.ts::date=s.day and q.ts::timestamp>=s.open and q.ts::timestamp<s.close
        where q.volume>0 and q.ts::date>='2022-01-01' order by stamp
    """, [path]).df().set_index("stamp")
    assert bars.index.is_unique
    by_day = bars.high.groupby(bars.index.normalize()).max()
    assert daily.loc["2022":].index.equals(by_day.index)
    daily_high = np.minimum(by_day.round(4), daily.High.round(2))
    rows, matched = [], []
    for event in events.itertuples(index=False):
        entry, target = event.entry_day, event.target
        i = daily.index.get_loc(entry)
        buy = round(daily.Open.iat[i], 2)
        assert target == round(daily.Close.iat[i-2], 2)
        # Mark the same stock holding bought and sold in the LEAPS execution minutes.
        if event.status == "entered":
            buy_i = bars.index.searchsorted(event.buy_time)
            assert bars.index[buy_i].date() == event.buy_time.date()
            if event.route == "sell_after_touch":
                sell_i = bars.index.searchsorted(event.exit_time)
                assert bars.index[sell_i].date() == event.exit_time.date()
                sell = bars.open.iat[sell_i]
            else:
                sell = daily.at[event.exit_time.normalize(), "Close"]
            dividend = divs.at[event.exit_time.normalize()]-divs.at[entry]
            matched.append(dict(symbol=symbol, signal=event.signal, decline=event.decline,
                                stock_net=cash_return(bars.open.iat[buy_i], sell, dividend, 5),
                                call_net=event.net_3pct))
        base = dict(symbol=symbol, signal=event.signal, decline=event.decline, entry=entry,
                    target=target, buy=buy)
        if buy >= target:
            rows.append(dict(**base, rule="gap_already_recovered"))
            continue
        highs = daily_high.loc[entry:]
        qualifying = highs[highs>=target]
        touch, next_print = pd.NaT, pd.NaT
        if not qualifying.empty:
            day = qualifying.index[0]
            h = bars.high.loc[day:cal.at[day, "close"]].round(4)
            touch = h.index[h>=target][0]
            j = bars.index.searchsorted(touch, side="right")
            if j < len(bars):
                next_print = bars.index[j]
        deadlines = {"through_end": STOP,
                     "18months": daily.index[daily.index.searchsorted(entry+pd.DateOffset(months=18), side="right")-1],
                     "20sessions": daily.index[i+19], "60sessions": daily.index[i+59]}
        for rule, deadline in deadlines.items():
            end = cal.at[deadline, "close"]
            if pd.notna(next_print) and next_print <= end:
                end, sell, why = next_print, bars.at[next_print, "open"], "rebound"
            else:
                sell, why = daily.at[deadline, "Close"], "marked_at_end" if rule=="through_end" else "time_exit"
            dividend = divs.at[end.normalize()]-divs.at[entry]
            # Only lows in completed minutes before the exit are included.
            prior_low = bars.low.iloc[bars.index.searchsorted(entry):bars.index.searchsorted(end)].min()
            low = min(buy, sell, prior_low)
            row = dict(**base, rule=rule, exit=end, sell=sell, dividends=dividend, reason=why,
                       touch=touch if pd.notna(touch) and touch<=end else pd.NaT,
                       days=(end.normalize()-entry).days, worst_price_change=low/buy-1)
            for bps in COST_BPS:
                row[f"net_{bps}bp"] = cash_return(buy, sell, dividend, bps)
            rows.append(row)
    return pd.DataFrame(rows), pd.DataFrame(matched)


def summarize(events):
    rows = []
    for lo, hi in BUCKETS:
        group = events[(events.decline>=lo)&(events.decline<hi)]
        for rule,g in group[group.exit.notna()].groupby("rule"):
            free = {}
            eligible = []
            for i,t in g.sort_values(["entry","symbol"]).iterrows():
                if t.entry > free.get(t.symbol,pd.Timestamp.min):
                    eligible.append(i)
                    free[t.symbol] = t.exit
            for mode, trades in [("all",g),("one_per_stock",g.loc[eligible])]:
                rows.append(dict(low=lo, high=hi, rule=rule, mode=mode, trades=len(trades),
                                 recovered=(trades.reason=="rebound").sum(), win=(trades.net_5bp>0).mean(),
                                 mean_net=trades.net_5bp.mean(), median_net=trades.net_5bp.median(),
                                 worst_net=trades.net_5bp.min(), median_days=trades.days.median(),
                                 mean_days=trades.days.mean(), longest_days=trades.days.max(),
                                 interim_low=trades.worst_price_change.min(),
                                 mean_net_10bp=trades.net_10bp.mean(), mean_net_25bp=trades.net_25bp.mean()))
    return pd.DataFrame(rows)


if __name__=="__main__":
    cal = xcals.get_calendar("XNYS").schedule.loc["2022":STOP, ["open","close"]].copy()
    cal.index = pd.DatetimeIndex(cal.index).tz_localize(None)
    for col in cal:
        cal[col] = cal[col].dt.tz_convert("America/New_York").dt.tz_localize(None)
    con = duckdb.connect()
    con.execute("set timezone='America/New_York'")
    con.register("sessions",cal.rename_axis("day").reset_index())
    events = pd.read_csv(OUT/"events.csv", parse_dates=["entry_day","signal","buy_time","exit_time"])
    pairs = [stock_events(s,events[events.symbol==s],con,cal) for s in SYMBOLS]
    stocks = pd.concat([a for a,_ in pairs],ignore_index=True)
    matched = pd.concat([b for _,b in pairs],ignore_index=True)
    summary = summarize(stocks)
    assert not stocks.duplicated(["symbol","signal","rule"]).any()
    assert len(matched)==events.status.eq("entered").sum()
    assert stocks.groupby(["symbol","signal"]).ngroups == len(events)
    for name, frame in [("stock_events",stocks),("stock_results",summary),("stock_call_pairs",matched)]:
        frame.to_csv(OUT/f"{name}.csv",index=False)
    print(summary[(summary.rule=="through_end")&(summary["mode"]=="all")].round(4).to_string(index=False))

