"""Collect the numbers shown in the team report into outputs/report_data.json (all derived from run outputs)."""
import json, sys
from collections import Counter, defaultdict
from pathlib import Path
import numpy as np
sys.path.insert(0, "src")
from common import OUTPUTS_DIR, load_split, read_jsonl, load_llm_labels, evaluate, parent_fn
from llm_label import PRICES, cost_of

data = {}
for ds in ("banking77", "abcd"):
    d = {}
    # Zero-shot LLM results on test_llm
    gold = {r["id"]: r["label"] for r in load_split(ds, "test_llm")}
    llm = {}
    for path in sorted((OUTPUTS_DIR / "llm_labels" / ds).glob("*.jsonl")):
        latest = {r["id"]: r for r in read_jsonl(path) if r["split"] == "test_llm"}
        if not latest: continue
        ids = [i for i in gold if i in latest]
        m = evaluate([gold[i] for i in ids], [latest[i].get("pred") or "<invalid>" for i in ids], parent_of=parent_fn(ds))
        model = path.stem.split("-")[0]
        llm[path.stem] = {"acc": m["accuracy"], "f1": m["macro_f1"], "coarse": m.get("coarse_accuracy"), "n": m["n"],
                          "cost_per_1k": sum(cost_of(latest[i]["usage"], PRICES[model]) for i in ids) / len(ids) * 1000}
    d["llm"] = llm
    # Students
    groups = defaultdict(list)
    for p in (OUTPUTS_DIR / "runs" / ds).glob("*/metrics.json"):
        m = json.loads(p.read_text(encoding="utf-8"))
        if "tfidf_logreg" in m:
            groups[f"tfidf|{m['labels']}|{m['train_split']}"].append(m)
        elif "calibrated_human" in m and m.get("calib", "train") == "train":
            groups[f"bert|{m['labels']}{'+agree' if m.get('agree_with') else ''}|{m['train_split']}"].append(m)
    students = {}
    for k, runs in groups.items():
        if k.startswith("tfidf"):
            t = runs[0]["tfidf_logreg"]["test"]
            students[k] = {"acc": [t["accuracy"]], "f1": [t["macro_f1"]], "n_train": runs[0]["n_train"]}
            continue
        cov = lambda r: [c for c in r["calibrated_human"]["test"]["coverage"] if c["threshold"] == 0.9][0]
        students[k] = {
            "acc": [r["calibrated"]["test"]["accuracy"] for r in runs],
            "f1": [r["calibrated"]["test"]["macro_f1"] for r in runs],
            "ece_uncal": [r["uncalibrated"]["test"]["ece"] for r in runs],
            "ece_train": [r["calibrated_train"]["test"]["ece"] for r in runs],
            "ece_human": [r["calibrated_human"]["test"]["ece"] for r in runs],
            "cov90": [cov(r)["coverage"] for r in runs], "acc90": [cov(r)["accuracy_on_covered"] for r in runs],
            "n_train": int(np.mean([r["n_train"] for r in runs])),
            "latency_ms": float(np.median([r["latency_ms_batch1"] for r in runs])),
            "train_min": float(np.mean([r["train_minutes"] for r in runs])),
        }
    d["students"] = students
    # Routing: student keeps its most confident share, Opus (v2-medium) answers the rest. test_llm subset.
    opus = load_llm_labels(ds, "opus-v2-medium")
    curves = []
    for seed in (42, 43, 44):
        P = [p for p in read_jsonl(OUTPUTS_DIR / "runs" / ds / f"ModernBERT-base__opus-v2-medium__train_full__seed{seed}" / "predictions.jsonl") if p["id"] in gold]
        order = np.argsort(-np.array([p["confidence"] for p in P]))
        rows = []
        for share in range(0, 101, 5):
            k = round(share / 100 * len(P)); keep = set(order[:k].tolist())
            overall = np.mean([(P[i]["pred"] if i in keep else opus.get(P[i]["id"])) == P[i]["gold"] for i in range(len(P))])
            student_part = np.mean([P[i]["pred"] == P[i]["gold"] for i in keep]) if keep else None
            rows.append((share, overall, student_part))
        curves.append(rows)
    d["routing"] = [{"share": curves[0][j][0],
                     "overall": float(np.mean([c[j][1] for c in curves])),
                     "student_part": None if curves[0][j][2] is None else float(np.mean([c[j][2] for c in curves]))}
                    for j in range(len(curves[0]))]
    # Agreement Opus vs Sonnet on the training pool
    g = {r["id"]: r["label"] for r in load_split(ds, "train_full")}
    s = load_llm_labels(ds, "sonnet-v2-medium")
    ids = [i for i in g if i in opus and i in s]
    agree = [i for i in ids if opus[i] == s[i]]; dis = [i for i in ids if opus[i] != s[i]]
    d["agreement"] = {"n": len(ids), "agree_rate": len(agree) / len(ids),
                      "opus_acc_all": float(np.mean([opus[i] == g[i] for i in ids])),
                      "opus_acc_agree": float(np.mean([opus[i] == g[i] for i in agree])),
                      "opus_acc_disagree": float(np.mean([opus[i] == g[i] for i in dis])),
                      "errors_in_disagree_share": sum(opus[i] != g[i] for i in dis) / max(1, sum(opus[i] != g[i] for i in ids))}
    # Teacher confusions before/after guidelines (3,000-row train split)
    tr = {r["id"]: r["label"] for r in load_split(ds, "train")}
    v1 = load_llm_labels(ds, "opus")
    c1 = Counter((tr[i], v1[i]) for i in tr if i in v1 and v1[i] != tr[i])
    c2 = Counter((tr[i], opus[i]) for i in tr if i in opus and opus[i] != tr[i])
    d["confusions"] = [{"gold": a, "pred": b, "v1": n, "v2": c2.get((a, b), 0)} for (a, b), n in c1.most_common(8)]
    d["teacher_train_acc"] = {"v1": float(np.mean([v1.get(i) == tr[i] for i in tr])), "v2": float(np.mean([opus.get(i) == tr[i] for i in tr]))}
    data[ds] = d

# Spend per labeling run (all rows ever written, list prices)
spend = {}
for ds in ("banking77", "abcd"):
    for path in (OUTPUTS_DIR / "llm_labels" / ds).glob("*.jsonl"):
        model = path.stem.split("-")[0]
        spend[f"{ds}/{path.stem}"] = sum(cost_of(r["usage"], PRICES[model]) for r in read_jsonl(path))
data["spend"] = spend
data["spend_total"] = sum(spend.values())
Path("outputs/report_data.json").write_text(json.dumps(data, indent=1), encoding="utf-8")
print("total spend", round(data["spend_total"], 2))
for ds in ("banking77", "abcd"):
    print(ds, json.dumps(data[ds]["agreement"]), data[ds]["teacher_train_acc"])
    for c in data[ds]["confusions"]: print("  ", c)
    print("  routing", [(r["share"], round(r["overall"]*100,1)) for r in data[ds]["routing"][::4]])
