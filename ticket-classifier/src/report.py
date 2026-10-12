"""Collect every run into one comparison table (mean ± std over seeds): outputs/report.md.

Usage: python src/report.py
"""
from __future__ import annotations

import json
from collections import defaultdict

import numpy as np

from common import DATASETS, OUTPUTS_DIR, evaluate, load_split, parent_fn, read_jsonl
from llm_label import PRICES, cost_of

THRESHOLD = 0.9


def mean_std(values: list[float], pct: bool = True) -> str:
    vals = [v for v in values if v is not None]
    if not vals:
        return "–"
    scale = 100 if pct else 1
    m = np.mean(vals) * scale
    digits = 1 if pct else 3
    if len(vals) == 1:
        return f"{m:.{digits}f}"
    return f"{m:.{digits}f} ± {np.std(vals) * scale:.{digits}f}"


def coverage(res: dict) -> tuple[float | None, float | None]:
    for c in res.get("coverage", []):
        if c["threshold"] == THRESHOLD:
            return c["coverage"], c["accuracy_on_covered"]
    return None, None


def student_rows(dataset: str) -> list[list[str]]:
    groups: dict[tuple, list[dict]] = defaultdict(list)
    for path in (OUTPUTS_DIR / "runs" / dataset).glob("*/metrics.json"):
        m = json.loads(path.read_text(encoding="utf-8"))
        if "tfidf_logreg" in m:
            groups[("TF-IDF + LogReg", m["labels"], None, m["train_split"])].append(m)
        elif "calibrated_human" in m and m.get("calib", "train") == "train":
            groups[("ModernBERT-base", m["labels"], m.get("agree_with"), m["train_split"])].append(m)

    order = {"human": 0, "opus": 1}
    rows = []
    for key in sorted(groups, key=lambda k: (k[0] != "ModernBERT-base", order.get(k[1], 2), k[1], k[2] or "", k[3])):
        method, labels, agree, split = key
        runs = groups[key]
        label_tag = labels + (f" ∩ {agree}" if agree else "")
        if method == "TF-IDF + LogReg":
            tests = [r["tfidf_logreg"]["test"] for r in runs]
            rows.append([method, label_tag, split, str(runs[0]["n_train"]), str(len(runs)),
                         mean_std([t["accuracy"] for t in tests]), mean_std([t["macro_f1"] for t in tests]),
                         "–", "–", "–", "<1"])
            continue
        n_train = int(np.mean([r["n_train"] for r in runs]))
        acc = [r["calibrated"]["test"]["accuracy"] for r in runs]
        f1 = [r["calibrated"]["test"]["macro_f1"] for r in runs]
        ece_train = [r["calibrated_train"]["test"]["ece"] for r in runs]
        ece_human = [r["calibrated_human"]["test"]["ece"] for r in runs]
        cov = [coverage(r["calibrated_human"]["test"]) for r in runs]
        latency = np.mean([r["latency_ms_batch1"] for r in runs])
        rows.append([method, label_tag, split, str(n_train), str(len(runs)), mean_std(acc), mean_std(f1),
                     mean_std(ece_train, pct=False), mean_std(ece_human, pct=False),
                     f"{mean_std([c for c, _ in cov])} / {mean_std([a for _, a in cov])}", f"{latency:.0f}"])
    return rows


def llm_rows(dataset: str) -> list[list[str]]:
    gold = {r["id"]: r["label"] for r in load_split(dataset, "test_llm")}
    rows = []
    for path in sorted((OUTPUTS_DIR / "llm_labels" / dataset).glob("*.jsonl")):
        latest = {}
        for r in read_jsonl(path):
            if r["split"] == "test_llm":
                latest[r["id"]] = r
        if not latest:
            continue
        ids = [i for i in gold if i in latest]
        m = evaluate([gold[i] for i in ids], [latest[i].get("pred") or "<invalid>" for i in ids], parent_of=parent_fn(dataset))
        model = path.stem.split("-")[0]
        per_1k = sum(cost_of(latest[i]["usage"], PRICES[model]) for i in ids) / len(ids) * 1000
        coarse = f" (coarse {m['coarse_accuracy'] * 100:.1f})" if "coarse_accuracy" in m else ""
        rows.append([f"Claude {path.stem}", f"{m['accuracy'] * 100:.1f}{coarse}", f"{m['macro_f1'] * 100:.1f}",
                     str(m["n"]), f"${per_1k:.2f}"])
    return rows


def main() -> None:
    lines = ["# Results", "",
             "Scored against the official human-labeled test set. Students: mean ± std over seeds.",
             "ECE = expected calibration error (lower is better), after temperature scaling on either the dev set",
             "with the training label source, or 300 human-labeled dev rows (the 'semi-gold' review set).",
             f"Coverage / acc: share of test tickets with calibrated (human-300) confidence ≥ {THRESHOLD}, and accuracy on them.",
             ""]
    for ds in DATASETS:
        lines += [f"## {ds}", "", "### Students (trained classifiers)", "",
                  "| Method | Train labels | Split | n_train | Seeds | Acc % | Macro-F1 % | ECE (train-label calib) "
                  f"| ECE (human-300 calib) | Coverage / acc @≥{THRESHOLD} % | Latency ms |",
                  "|" + "---|" * 11]
        lines += ["| " + " | ".join(r) + " |" for r in student_rows(ds)]
        lines += ["", "### Zero-shot LLMs (on the test_llm subset)", "",
                  "| Model / prompt / effort | Acc % | Macro-F1 % | n | Cost per 1k tickets |", "|---|---|---|---|---|"]
        lines += ["| " + " | ".join(r) + " |" for r in llm_rows(ds)]
        lines.append("")
    out = OUTPUTS_DIR / "report.md"
    out.write_text("\n".join(lines), encoding="utf-8")
    print(f"Written to {out}")


if __name__ == "__main__":
    main()
