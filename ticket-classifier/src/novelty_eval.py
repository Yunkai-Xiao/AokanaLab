"""New-issue detection, step 2: score tickets for novelty and simulate streams in which a new complaint type appears.

CPU only; reads the features written by novelty_features.py (and novelty_llm.py's "none of the above" labels if
present). Two questions:

1. Per ticket: how well does each novelty score separate held-out-intent tickets from normal ones (AUROC)?
2. Per stream: normal traffic arrives in windows of fixed size; from window BURN_IN on, one held-out intent starts
   to appear and grows by RAMP_STEP tickets per window. Each window, tickets of the last SPAN windows whose novelty
   score is above a threshold set on known-intent dev rows are clustered (HDBSCAN). A cluster is "new" when its
   members have few look-alikes among the tickets flagged in past traffic (burst_score >= NEW_BURST): recurring
   confusing cases always form clusters, a new issue is a cluster with no history. An alert fires
   when a new cluster reaches ALERT_SIZE members. ALERT_SIZE is the smallest size whose false-alarm rate on streams
   with no new intent stays at or under FA_TARGET per window. Reported: how many complaints of the new type had
   arrived when the first correct alert (cluster at least half made of the new intent) fired.

The detector settings below were chosen on the TF-IDF stand-in for BANKING77 and then frozen for the ModernBERT runs.

Usage:
  python src/novelty_eval.py --dataset banking77 --backend bert      # every holdout run found for that backend
Writes results.json and alerts.json per run, and outputs/novelty/<dataset>/<backend>__summary.json / .md.
"""
from __future__ import annotations

import argparse
import json
from collections import deque

import numpy as np
from scipy.special import logsumexp, softmax
from sklearn.cluster import HDBSCAN
from sklearn.covariance import LedoitWolf
from sklearn.metrics import roc_auc_score

from common import DATASETS, read_jsonl, write_json
from novelty_features import NOVELTY_DIR

WINDOW = {"banking77": 300, "abcd": 100}   # normal tickets per window
HISTORY_SHARE = 0.5   # share of known-intent test tickets kept aside as "last week's traffic"
RAMP_STEP = {"banking77": 2, "abcd": 1}    # new-intent tickets added per window: step, 2*step, 3*step, ...
BURN_IN = 4
RAMP_WINDOWS = 10
SPAN = 3              # windows kept in the rolling pool
FLAG_QUANTILE = 0.85  # flag tickets more novel than 85% of known-intent dev tickets
NEW_BURST = 0.5      # cluster burst score needed to count as new (see burst_score)
MIN_CLUSTER = 4
FA_TARGET = 0.01      # at most one false alarm per 100 windows on streams with no new intent
K_NEIGHBORS = 10
REPEATS = 5           # streams per held-out intent
NULL_STREAMS = 40
CONFIDENT = 0.9       # the cascade's threshold: below it the ticket goes to the LLM

CONFIGS = [  # (flag score, embedding used for clustering)
    ("msp", "gen"), ("energy", "gen"), ("maha", "gen"), ("knn_gen", "gen"), ("combo", "gen"),
    ("msp", "clf"), ("knn_clf", "clf"), ("llm_none", "gen"),
]
SCORE_NAMES = {
    "msp": "low confidence (1 - max prob)", "energy": "energy score", "maha": "Mahalanobis (student emb.)",
    "knn_clf": "kNN distance, student emb.", "knn_gen": "kNN distance, general emb.",
    "combo": "low confidence + kNN general", "llm_none": "LLM says 'none of the above'",
}


def knn_distance(emb: np.ndarray, is_mem: np.ndarray, k: int = K_NEIGHBORS, chunk: int = 2048) -> np.ndarray:
    """Cosine distance to the k-th nearest training ticket (excluding the ticket itself)."""
    e = emb / (np.linalg.norm(emb, axis=1, keepdims=True) + 1e-12)
    mem_idx = np.flatnonzero(is_mem)
    m = e[mem_idx]
    out = np.empty(len(e), dtype=np.float32)
    for s in range(0, len(e), chunk):
        sims = e[s:s + chunk] @ m.T
        rows = np.arange(s, min(s + chunk, len(e)))
        self_pos = np.searchsorted(mem_idx, rows)
        hit = (self_pos < len(mem_idx)) & (mem_idx[np.minimum(self_pos, len(mem_idx) - 1)] == rows)
        sims[np.flatnonzero(hit), self_pos[hit]] = -np.inf
        out[s:s + chunk] = 1 - np.partition(sims, -k, axis=1)[:, -k]
    return out


def mahalanobis(emb: np.ndarray, is_mem: np.ndarray, labels: np.ndarray) -> np.ndarray:
    """Min over classes of the Mahalanobis distance with a shared (shrunk) covariance."""
    x_mem, y_mem = emb[is_mem], labels[is_mem]
    classes = np.unique(y_mem)
    mus = np.stack([x_mem[y_mem == c].mean(0) for c in classes])
    centered = x_mem - mus[np.searchsorted(classes, y_mem)]
    prec = LedoitWolf().fit(centered).precision_
    xp = emb @ prec
    d = (xp * emb).sum(1)[:, None] - 2 * xp @ mus.T + ((mus @ prec) * mus).sum(1)[None, :]
    return d.min(1)


def novelty_scores(z, meta: dict, llm: dict[str, str] | None) -> tuple[dict, np.ndarray]:
    logits = z["logits"].astype(np.float64)
    pool = z["pool"]
    is_mem = pool == "memory"
    conf = softmax(logits / meta["temperature"], axis=1).max(1)
    clf, gen = z["clf_emb"].astype(np.float32), z["gen_emb"].astype(np.float32)
    s = {
        "msp": 1 - conf,
        "energy": -logsumexp(logits, axis=1),
        "maha": mahalanobis(clf, is_mem, z["train_label"]),
        "knn_clf": knn_distance(clf, is_mem),
        "knn_gen": knn_distance(gen, is_mem),
    }
    calib = pool == "calib"
    pct = {k: percentile(v, v[calib]) for k, v in s.items()}
    s["combo"] = (pct["msp"] + pct["knn_gen"]) / 2
    if llm is not None:  # only tickets the cascade sends to the LLM can be flagged this way
        none = np.array([llm.get(i) == "none_of_the_above" for i in z["ids"]])
        s["llm_none"] = ((conf < CONFIDENT) & none).astype(np.float64)
    return s, conf


def percentile(values: np.ndarray, reference: np.ndarray) -> np.ndarray:
    return np.searchsorted(np.sort(reference), values, side="right") / len(reference)


def run_stream(rng, known_idx, novel_idx, flagged, emb, past, gold, target, n_window, step):
    """One simulated stream; returns per-window records with every cluster found in the flagged pool."""
    windows: deque = deque(maxlen=SPAN)
    records, cum, ptr = [], 0, 0
    for t in range(BURN_IN + RAMP_WINDOWS):
        recent = np.concatenate(list(windows)) if windows else np.array([], dtype=int)
        avail = np.setdiff1d(known_idx, recent, assume_unique=True)
        win = rng.choice(avail, n_window, replace=False)
        n_new = 0
        if novel_idx is not None and t >= BURN_IN:
            n_new = min(step * (t - BURN_IN + 1), len(novel_idx) - ptr)
            win = np.concatenate([win, novel_idx[ptr:ptr + n_new]])
            ptr += n_new
        cum += n_new
        windows.append(win)
        pool = np.concatenate(list(windows))
        fl = np.sort(pool[flagged[pool]])
        clusters = []
        if len(fl) > MIN_CLUSTER:
            lab = HDBSCAN(min_cluster_size=MIN_CLUSTER, copy=True).fit_predict(emb[fl])
            ref = np.concatenate([fl, past])
            p0 = len(fl) / len(ref)  # share of current tickets among the neighbors if nothing changed
            for c in set(lab.tolist()) - {-1}:
                members = fl[lab == c]
                clusters.append({
                    "size": int(len(members)), "newness": burst_score(emb, members, ref, len(fl), p0),
                    "purity": float(np.mean(gold[members] == target)) if target else 0.0,
                    "members": members.tolist(),
                })
        records.append({"t": t, "injected": n_new, "cum": cum, "flagged_in_window": int(flagged[win].sum()),
                        "clusters": clusters})
    return records


def burst_score(emb, members, ref, n_current, p0, k: int = K_NEIGHBORS) -> float:
    """How much more often the cluster's neighbors come from current traffic than from past flagged traffic.

    For each member, take its k nearest flagged tickets among (current pool + past flagged tickets) and the share
    that are current. A recurring confusing case has past look-alikes, so the share stays near p0; a new issue has
    none, so it goes to 1. Returns (median share - p0) / (1 - p0): 0 = like the past, 1 = nothing like it before.
    """
    sims = emb[members] @ emb[ref].T
    pos = np.searchsorted(ref[:n_current], members)  # members are in the current part; drop self-matches
    sims[np.arange(len(members)), pos] = -np.inf
    top = np.argpartition(sims, -k, axis=1)[:, -k:]
    share = np.median((top < n_current).mean(1))
    return float((share - p0) / (1 - p0))


def alerting(clusters: list[dict], size: int) -> list[dict]:
    return [c for c in clusters if c["size"] >= size and c["newness"] >= NEW_BURST]


def evaluate_config(null_streams, inj_streams, max_size: int = 60) -> dict:
    null_windows = [w for s in null_streams for w in s]
    curve = []
    for size in range(MIN_CLUSTER, max_size + 1):
        fa = float(np.mean([bool(alerting(w["clusters"], size)) for w in null_windows]))
        delays, windows_after = [], []
        for s in inj_streams:
            hit = next((w for w in s["records"] if any(c["purity"] >= 0.5 for c in alerting(w["clusters"], size))), None)
            delays.append(hit["cum"] if hit else None)
            windows_after.append(hit["t"] - BURN_IN + 1 if hit else None)
        found = [d for d in delays if d is not None]
        curve.append({"alert_size": size, "false_alarm_rate": fa, "detection_rate": len(found) / len(delays),
                      "median_complaints": float(np.median(found)) if found else None,
                      "median_windows": float(np.median([w for w in windows_after if w is not None])) if found else None})
        if fa == 0 and not found:
            break
    ok = [c for c in curve if c["false_alarm_rate"] <= FA_TARGET]
    return {"operating_point": ok[0] if ok else None, "curve": curve}


def volume_baseline(null_streams, inj_streams) -> dict:
    """No clustering: alert when the number of low-confidence tickets in a window is unusually high."""
    counts = [w["flagged_in_window"] for s in null_streams for w in s]
    threshold = float(np.quantile(counts, 1 - FA_TARGET))
    delays = []
    for s in inj_streams:
        hit = next((w for w in s["records"] if w["t"] >= BURN_IN and w["flagged_in_window"] > threshold), None)
        delays.append(hit["cum"] if hit else None)
    found = [d for d in delays if d is not None]
    return {"threshold": threshold, "detection_rate": len(found) / len(delays),
            "median_complaints": float(np.median(found)) if found else None}


def evaluate_run(run_dir, dataset: str, configs_wanted: list[str] | None = None) -> dict:
    z = np.load(run_dir / "features.npz", allow_pickle=False)
    meta = json.loads((run_dir / "meta.json").read_text(encoding="utf-8"))
    llm_path = run_dir / "llm_none.jsonl"
    llm = {r["id"]: r["pred"] for r in read_jsonl(llm_path) if r.get("pred")} if llm_path.exists() else None
    scores, conf = novelty_scores(z, meta, llm)
    pool, gold, ids = z["pool"], z["gold"], z["ids"]
    calib = pool == "calib"
    eval_mask = np.isin(pool, ("test_known", "novel"))
    # Known-intent test tickets are split: "history" stands for past traffic the monitor has already seen, the rest
    # feeds the simulated streams. A cluster only counts as new if it is far from training tickets AND from the
    # tickets that past traffic already flagged; otherwise every recurring confusing case would raise an alert.
    test_known = np.flatnonzero(pool == "test_known")
    perm = np.random.default_rng(0).permutation(test_known)
    n_hist = int(HISTORY_SHARE * len(perm))
    history = np.zeros(len(pool), dtype=bool)
    history[perm[:n_hist]] = True
    history |= calib
    known_idx = np.sort(perm[n_hist:])
    is_novel = (pool == "novel")[eval_mask]

    per_ticket = {}
    for name, v in scores.items():
        if name == "llm_none":  # binary flag: report recall and false-positive rate instead of AUROC
            per_ticket[name] = {"recall_novel": float(v[pool == "novel"].mean()),
                                "fpr_known": float(v[pool == "test_known"].mean())}
            continue
        thr = np.quantile(v[calib], FLAG_QUANTILE)
        per_ticket[name] = {"auroc": float(roc_auc_score(is_novel, v[eval_mask])),
                            "recall_novel_at_flag": float((v[pool == "novel"] >= thr).mean()),
                            "fpr_known_at_flag": float((v[pool == "test_known"] >= thr).mean())}
    cascade = {"novel_confident_share": float((conf[pool == "novel"] >= CONFIDENT).mean()),
               "known_confident_share": float((conf[pool == "test_known"] >= CONFIDENT).mean())}

    embs = {"gen": z["gen_emb"].astype(np.float32), "clf": z["clf_emb"].astype(np.float32)}
    n_window, step = WINDOW[dataset], RAMP_STEP[dataset]
    configs, alerts, null_cache = {}, {}, {}
    for flag_name, emb_name in CONFIGS:
        if flag_name not in scores or (configs_wanted and f"{flag_name}|{emb_name}" not in configs_wanted):
            continue
        v = scores[flag_name]
        flagged = v > 0.5 if flag_name == "llm_none" else v >= np.quantile(v[calib], FLAG_QUANTILE)
        past = np.flatnonzero(flagged & history)
        nulls = [run_stream(np.random.default_rng(10_000 + i), known_idx, None, flagged, embs[emb_name],
                            past, gold, None, n_window, step) for i in range(NULL_STREAMS)]
        inj = []
        for j, intent in enumerate(meta["holdout"]):
            for r in range(REPEATS):
                rng = np.random.default_rng(1000 * j + r)
                novel_idx = rng.permutation(np.flatnonzero((pool == "novel") & (gold == intent)))
                inj.append({"intent": intent, "repeat": r,
                            "records": run_stream(rng, known_idx, novel_idx, flagged, embs[emb_name],
                                                  past, gold, intent, n_window, step)})
        key = f"{flag_name}|{emb_name}"
        configs[key] = evaluate_config(nulls, inj)
        configs[key]["flag_rate_known"] = float(flagged[known_idx].mean())
        if flag_name == "msp":
            null_cache[emb_name] = (nulls, inj)
        alerts[key] = collect_alerts(configs[key]["operating_point"], nulls, inj, ids, gold, conf)
    volume = volume_baseline(*null_cache["gen"]) if "gen" in null_cache else None

    results = {"run": run_dir.name, "dataset": dataset, "holdout": meta["holdout"],
               "test_known_accuracy": meta["test_known_accuracy"], "per_ticket": per_ticket, "cascade": cascade,
               "stream": {"window": n_window, "ramp_step": step, "burn_in": BURN_IN, "span": SPAN,
                          "flag_quantile": FLAG_QUANTILE, "new_burst": NEW_BURST, "fa_target": FA_TARGET},
               "configs": configs, "volume_baseline": volume}
    write_json(run_dir / "results.json", results)
    write_json(run_dir / "alerts.json", alerts)
    return results


def collect_alerts(op, nulls, inj, ids, gold, conf) -> dict:
    """Member ids of the first alerting cluster per stream at the operating point (for LLM naming and inspection)."""
    if op is None:
        return {"alert_size": None, "detections": [], "false_alarms": []}
    size = op["alert_size"]

    def pack(c, **extra):
        return {**extra, "size": c["size"], "purity": c["purity"], "newness": c["newness"],
                "member_ids": [str(ids[m]) for m in c["members"]],
                "member_gold": [str(gold[m]) for m in c["members"]]}
    detections, false_alarms = [], []
    for s in inj:
        if s["repeat"] != 0:
            continue
        for w in s["records"]:
            hits = alerting(w["clusters"], size)
            good = [c for c in hits if c["purity"] >= 0.5]
            if good:
                detections.append(pack(max(good, key=lambda c: c["size"]), intent=s["intent"], cum=w["cum"], t=w["t"]))
                break
    for i, s in enumerate(nulls):
        for w in s:
            for c in alerting(w["clusters"], size):
                false_alarms.append(pack(c, stream=i, t=w["t"]))
    return {"alert_size": size, "detections": detections, "false_alarms": false_alarms[:10]}


def summarize(dataset: str, backend: str, runs: list[dict]) -> None:
    keys = list(dict.fromkeys(k for r in runs for k in r["configs"]))  # LLM flags may exist for some runs only

    def mean(xs):
        xs = [x for x in xs if x is not None]
        return float(np.mean(xs)) if xs else None
    table = {}
    for k in keys:
        with_k = [r for r in runs if k in r["configs"]]
        ops = [r["configs"][k]["operating_point"] for r in with_k]
        table[k] = {
            "n_runs": len(with_k),
            "alert_size": mean([o and o["alert_size"] for o in ops]),
            "detection_rate": mean([o["detection_rate"] if o else 0.0 for o in ops]),
            "median_complaints": mean([o and o["median_complaints"] for o in ops]),
            "median_windows": mean([o and o["median_windows"] for o in ops]),
            "flag_rate_known": mean([r["configs"][k]["flag_rate_known"] for r in with_k]),
        }
    scores = sorted({s for r in runs for s in r["per_ticket"]})
    per_ticket = {}
    for s in scores:
        with_s = [r["per_ticket"][s] for r in runs if s in r["per_ticket"]]
        per_ticket[s] = {m: mean([x[m] for x in with_s]) for m in with_s[0]}
    summary = {
        "dataset": dataset, "backend": backend, "runs": [r["run"] for r in runs],
        "holdouts": {r["run"]: r["holdout"] for r in runs},
        "test_known_accuracy": mean([r["test_known_accuracy"] for r in runs]),
        "cascade": {k: mean([r["cascade"][k] for r in runs]) for k in runs[0]["cascade"]},
        "per_ticket": per_ticket, "stream": runs[0]["stream"], "configs": table,
        "volume_baseline": {k: mean([r["volume_baseline"][k] for r in runs if r["volume_baseline"]])
                            for k in ("threshold", "detection_rate", "median_complaints")},
    }
    out = NOVELTY_DIR / dataset / f"{backend}__summary"
    write_json(out.with_suffix(".json"), summary)

    st = summary["stream"]
    lines = [f"# New-issue detection: {dataset}, {backend} ({len(runs)} holdout sets)", "",
             f"Student accuracy on known-intent test tickets: {100 * summary['test_known_accuracy']:.1f}%. "
             f"New-intent tickets the student labels with confidence >= {CONFIDENT} (never reach the LLM): "
             f"{100 * summary['cascade']['novel_confident_share']:.1f}% "
             f"(known intents: {100 * summary['cascade']['known_confident_share']:.1f}%).", "",
             "## Per ticket", "", "| Score | AUROC | Recall on new intent at flag threshold | Known tickets flagged |",
             "|---|---|---|---|"]
    for s, m in per_ticket.items():
        if "auroc" in m:
            lines.append(f"| {SCORE_NAMES[s]} | {m['auroc']:.3f} | {100 * m['recall_novel_at_flag']:.1f}% | "
                         f"{100 * m['fpr_known_at_flag']:.1f}% |")
        else:
            lines.append(f"| {SCORE_NAMES[s]} | – | {100 * m['recall_novel']:.1f}% | {100 * m['fpr_known']:.1f}% |")
    lines += ["", "## Streams", "",
              f"{st['window']} normal tickets per window; the new intent starts after {st['burn_in']} windows and "
              f"grows by {RAMP_STEP[dataset]} tickets per window "
              f"({100 * RAMP_STEP[dataset] / st['window']:.1f}% of traffic in its first window). "
              f"Alert size chosen for <= {100 * st['fa_target']:.0f}% false-alarm windows on streams without a new intent.", "",
              "| Flag | Cluster on | Alert size | Detected | Complaints before alert (median) | Windows after start | Holdout sets |",
              "|---|---|---|---|---|---|---|"]
    for k, m in table.items():
        flag, emb = k.split("|")
        fmt = lambda x, f: "–" if x is None else f.format(x)  # noqa: E731
        lines.append(f"| {SCORE_NAMES[flag]} | {'general' if emb == 'gen' else 'student'} | "
                     f"{fmt(m['alert_size'], '{:.0f}')} | {fmt(m['detection_rate'] and 100 * m['detection_rate'], '{:.0f}%')} | "
                     f"{fmt(m['median_complaints'], '{:.0f}')} | {fmt(m['median_windows'], '{:.1f}')} | {m['n_runs']} |")
    vb = summary["volume_baseline"]
    if vb["detection_rate"] is not None:
        lines += ["", f"Volume baseline (alert when low-confidence tickets in a window exceed the 99th percentile of "
                      f"normal windows, no clustering): detected {100 * vb['detection_rate']:.0f}%, median "
                      f"{vb['median_complaints'] or float('nan'):.0f} complaints before alert."]
    out.with_suffix(".md").write_text("\n".join(lines) + "\n", encoding="utf-8")
    print("\n".join(lines))


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--dataset", choices=DATASETS, required=True)
    ap.add_argument("--backend", default="bert")
    ap.add_argument("--holdouts", default="*", help='e.g. "0" to evaluate one holdout set only')
    ap.add_argument("--configs", default=None, help='comma-separated subset, e.g. "msp|gen,combo|gen"')
    ap.add_argument("--summary-only", action="store_true", help="rebuild the summary from existing results.json")
    args = ap.parse_args()
    wanted = args.configs.split(",") if args.configs else None
    run_dirs = sorted((NOVELTY_DIR / args.dataset).glob(f"{args.backend}__holdout{args.holdouts}"))
    runs = []
    for d in run_dirs:
        if args.summary_only:
            runs.append(json.loads((d / "results.json").read_text(encoding="utf-8")))
            continue
        print(f"evaluating {d.name} ...")
        runs.append(evaluate_run(d, args.dataset, wanted))
    summarize(args.dataset, args.backend, runs)


if __name__ == "__main__":
    main()
