"""Replay the installed, pinned skill calculators in separate Python processes (both packages use the same module names)."""
import csv
from pathlib import Path
import sys

import pandas as pd
from scipy.signal import find_peaks

ROOT = Path(__file__).resolve().parent
SKILLS = Path.home() / ".codex" / "skills"


def breadth(frame, day):
    import market_breadth_analyzer as skill

    part = frame.loc[:day].copy()
    if len(part) < 200 or part.index[-1] != day:
        return {}
    long = part.Breadth_Index_200MA
    short = part.Breadth_Index_8MA
    peaks = find_peaks(long, distance=50, prominence=0.015)[0]
    troughs = find_peaks(-long, distance=50, prominence=0.015)[0]
    low = short[short < 0.4]
    low_points = find_peaks(-low, prominence=0.02)[0]
    for name, dates in [("Is_Peak", long.index[peaks]), ("Is_Trough", long.index[troughs]),
                        ("Is_Trough_8MA_Below_04", low.index[low_points])]:
        part[name] = part.index.isin(dates)
    summary = {"Average Peaks (200MA)": f"{long.iloc[peaks].mean():.3f}" if len(peaks) else "0",
               "Average Troughs (8MA < 0.4)": f"{low.iloc[low_points].mean():.3f}" if len(low_points) else "0"}
    rows = part.reset_index().to_dict("records")
    components = {
        "breadth_level_trend": skill.calculate_breadth_level_trend(rows),
        "ma_crossover": skill.calculate_ma_crossover(rows),
        "cycle_position": skill.calculate_cycle_position(rows),
        "bearish_signal": skill.calculate_bearish_signal(rows),
        "historical_percentile": skill.calculate_historical_percentile(rows, summary),
        "divergence": skill.calculate_divergence(rows, {"symbol": "SPY"}),
    }
    score = skill.calculate_composite_score(*component_inputs(components))
    return {"asof": day, "level": short.iloc[-1], "score": score["composite_score"]}


def component_inputs(components):
    return ({key: result["score"] for key, result in components.items()},
            {key: result.get("data_available", True) for key, result in components.items()})


def uptrend(frame, day):
    import uptrend_analyzer as skill
    from data_fetcher import build_summary_from_timeseries

    part = frame.loc[frame.date <= day]
    overall = part.loc[part.worksheet == "all"].sort_values("date")
    if len(overall) < 10 or (pd.Timestamp(day) - pd.Timestamp(overall.date.iloc[-1])).days > 4:
        return {}
    overall = overall.astype(object).where(overall.notna(), None).to_dict("records")
    result = {"asof": overall[-1]["date"], "level": overall[-1]["ma_10"]}
    sectors = part.loc[part.worksheet.str.startswith("sec_")].sort_values("date").groupby("worksheet").tail(1)
    if len(sectors) != 11 or (pd.Timestamp(day) - pd.to_datetime(sectors.date)).dt.days.max() > 4:
        return result
    latest = sectors.astype(object).where(sectors.notna(), None).set_index("worksheet").T.to_dict()
    summary = build_summary_from_timeseries(latest)
    components = {
        "market_breadth": skill.calculate_market_breadth(overall[-1], overall),
        "sector_participation": skill.calculate_sector_participation(summary, latest),
        "sector_rotation": skill.calculate_sector_rotation(summary, latest),
        "momentum": skill.calculate_momentum(overall, summary),
        "historical_context": skill.calculate_historical_context(overall),
    }
    rot, participation = components["sector_rotation"], components["sector_participation"]
    warnings = {"late_cycle": rot.get("late_cycle_flag", False), "high_spread": participation["spread"] > .40,
                "divergence": rot.get("divergence_flag", False)}
    score = skill.calculate_composite_score(*component_inputs(components), warnings, historical_data_points=components["historical_context"].get("data_points"))
    return {**result, "score": score["composite_score"]}


if __name__ == "__main__":
    name, *dates = sys.argv[1:]
    folder = {"breadth": "market-breadth-analyzer", "uptrend": "uptrend-analyzer"}[name]
    sys.path.insert(0, str(SKILLS / folder / "scripts"))
    frame = pd.read_csv(ROOT / "inputs" / (name + ".csv.gz"))
    if name == "breadth":
        frame = frame.set_index("Date").sort_index()
        assert frame.index.is_unique and frame.Bearish_Signal.dtype == bool
    else:
        assert not frame.duplicated(["worksheet", "date"]).any()
    calculate = breadth if name == "breadth" else uptrend
    writer = csv.DictWriter(sys.stdout, ["requested", "asof", "level", "score"])
    writer.writeheader()
    for day in dates:
        writer.writerow({"requested": day, **calculate(frame, day)})
