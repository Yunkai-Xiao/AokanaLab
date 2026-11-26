"""Verify event definition, return paths, last-day replay, and chronological comparison."""
import json
import subprocess
import sys
from io import StringIO

import numpy as np
import pandas as pd

from study import ROOT, LAST, HORIZONS

spy = pd.read_csv(ROOT / "inputs/spy.csv.gz", index_col="date").close
events = pd.read_csv(ROOT / "events.csv")
peak = spy.cummax()
cycles = spy.eq(peak).cumsum()
for threshold, table in events.groupby("threshold"):
    hits = spy[spy / peak <= 1-threshold].groupby(cycles).head(1)
    assert list(hits.index) == list(table.date)
    for row in table.itertuples():
        i = spy.index.get_loc(row.date)
        assert row.signal_date == spy.index[i-1]
        for n in HORIZONS:
            path = spy.iloc[i:i+n+1]
            expected = path.iloc[-1]/path.iloc[0]-1 if len(path) == n+1 else np.nan
            assert np.isclose(getattr(row, f"ret{n}"), expected, equal_nan=True)
            worst = min(path/path.iloc[0]-1) if len(path)==n+1 else np.nan
            assert np.isclose(getattr(row, f"worst_from_entry{n}"), worst, equal_nan=True)
            mdd = min(path/path.cummax()-1) if len(path)==n+1 else np.nan
            assert np.isclose(getattr(row, f"max_drawdown{n}"), mdd, equal_nan=True)

for skill, pattern in [("breadth","market_breadth_20*.json"), ("uptrend","uptrend_analysis_*.json")]:
    doc = json.loads(next((ROOT / "skill-runs").glob(pattern)).read_text(encoding="utf-8"))
    assert doc["data_provenance"]["as_of"] == LAST
    out = subprocess.check_output([sys.executable, str(ROOT/"score.py"),skill,LAST],text=True)
    score = pd.read_csv(StringIO(out)).score.iloc[0]
    assert score == doc["composite"]["composite_score"], (skill, score)
    print("Replayed official",skill,LAST,score)

sample = events.query("threshold == 0.08").dropna(subset=["breadth_score","ret63"]).sort_values("date")
assert len(sample)==8
train, test = sample.iloc[:4], sample.iloc[4:]
assert spy.index[spy.index.get_loc(train.date.iloc[-1])+63] < test.date.iloc[0]


def probability(frame):
    return ((frame.ret63 > 0).sum()+1)/(len(frame)+2)


def brier(probabilities):
    return np.mean((np.array(probabilities)-test.ret63.gt(0).to_numpy(dtype=int))**2)


baseline = probability(train)
groups = train.groupby(train.breadth_score.ge(40))
forecasts = [probability(groups.get_group(score >= 40)) for score in test.breadth_score]
print("Chronological test",test.date.tolist(),baseline,forecasts,brier(baseline),brier(forecasts))
for col in ["breadth_score","breadth_score_lag2"]:
    for group in [True,False]:
        rows=sample[sample[col].ge(40)==group]
        print(col, ">=40" if group else "<40", sum(rows.ret63>0), "/",len(rows))
print("SPY sessions:",len(spy),spy.index[0],spy.index[-1])
