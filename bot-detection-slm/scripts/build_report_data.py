"""Numbers and curves for the HTML report -> outputs/report_data.json, then fills report/template.html.

Reads each run's metrics and per-example scores, adds a TF-IDF + SLM ensemble (logistic regression on the two
scores' logits, fitted on val only), ROC curves on a log-FPR grid, and the SLM training curve.

Usage: python scripts/build_report_data.py
"""
from __future__ import annotations

import json
import sys
from pathlib import Path

import numpy as np
from sklearn.linear_model import LogisticRegression
from sklearn.metrics import roc_curve

sys.path.insert(0, str(Path(__file__).resolve().parent.parent / "src"))
from common import EVAL_SPLITS, OUTPUTS_DIR, ROOT, evaluate_split, load_cls, read_jsonl, write_json  # noqa: E402

BASELINE = "tfidf_char14__target"
BASELINE_FULL = "tfidf_char14__full"
SLM = "q08b_60k"
ZERO_SHOT = "q08b_zeroshot"
FPR_GRID = np.logspace(-4, 0, 81)


def scores_of(run: str, split: str) -> np.ndarray | None:
    path = OUTPUTS_DIR / "runs" / run / "scores" / f"{split}.jsonl"
    return np.array([r["score"] for r in read_jsonl(path)]) if path.exists() else None


def logit(p: np.ndarray) -> np.ndarray:
    p = np.clip(p, 1e-6, 1 - 1e-6)
    return np.log(p / (1 - p))


def roc_points(labels: np.ndarray, scores: np.ndarray) -> list[list[float]]:
    fpr, tpr, _ = roc_curve(labels, scores)
    return [[float(f), float(np.interp(f, fpr, tpr))] for f in FPR_GRID]


def main() -> None:
    rows = {s: load_cls(s) for s in EVAL_SPLITS}
    labels = {s: np.array([r["label"] for r in rows[s]]) for s in EVAL_SPLITS}

    scores = {run: {s: scores_of(run, s) for s in EVAL_SPLITS} for run in (BASELINE, BASELINE_FULL, SLM, ZERO_SHOT)}
    scores = {run: d for run, d in scores.items() if all(v is not None for v in d.values())}

    ens = LogisticRegression().fit(np.c_[logit(scores[SLM]["val"]), logit(scores[BASELINE]["val"])], labels["val"])
    scores["ensemble"] = {s: ens.predict_proba(np.c_[logit(scores[SLM][s]), logit(scores[BASELINE][s])])[:, 1]
                          for s in EVAL_SPLITS}

    data = {"runs": {}, "roc": {}, "ensemble_coef": ens.coef_[0].tolist(), "splits": {}}
    for run, by_split in scores.items():
        data["runs"][run] = {s: evaluate_split(rows[s], by_split[s]) for s in EVAL_SPLITS}
        data["roc"][run] = {s: roc_points(labels[s], by_split[s]) for s in EVAL_SPLITS}
    for s in EVAL_SPLITS:
        data["splits"][s] = {"n": int(len(labels[s])), "n_ai": int(labels[s].sum())}

    log = [json.loads(l) for l in (OUTPUTS_DIR / "runs" / SLM / "train_log.jsonl").read_text().splitlines() if l]
    data["train_curve"] = {"val": [[r["step"], r["val_auroc"], r["val_loss"]] for r in log if "val_auroc" in r],
                           "train": [[r["step"], r["loss"]] for r in log if "loss" in r]}
    data["train_args"] = json.loads((OUTPUTS_DIR / "runs" / SLM / "args.json").read_text())

    mac = ROOT / "data" / "botdet" / "mac_run" / "results" / "qwen35-2b-lora.json"
    if mac.exists():
        data["mac_run"] = json.loads(mac.read_text())

    write_json(OUTPUTS_DIR / "report_data.json", data)
    template = (ROOT / "report" / "template.html").read_text(encoding="utf-8")
    html = template.replace("/*__REPORT_DATA__*/null", json.dumps(data, separators=(",", ":")))
    (ROOT / "report" / "index.html").write_text(html, encoding="utf-8")
    for run in data["runs"]:
        print(run, {s: round(data["runs"][run][s]["overall"]["auroc"], 4) for s in EVAL_SPLITS})


if __name__ == "__main__":
    main()
