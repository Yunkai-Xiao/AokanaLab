"""Shared paths, I/O and evaluation metrics."""
from __future__ import annotations

import json
from pathlib import Path

import numpy as np
from sklearn.metrics import accuracy_score, f1_score

ROOT = Path(__file__).resolve().parent.parent
RAW_DIR = ROOT / "data" / "raw"
PROCESSED_DIR = ROOT / "data" / "processed"
OUTPUTS_DIR = ROOT / "outputs"
CONFIG_DIR = ROOT / "config"

DATASETS = ("banking77", "abcd")
CONFIDENCE_THRESHOLDS = (0.5, 0.7, 0.8, 0.9, 0.95)


def read_jsonl(path: Path) -> list[dict]:
    with open(path, encoding="utf-8") as f:
        return [json.loads(line) for line in f if line.strip()]


def write_jsonl(path: Path, rows: list[dict]) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with open(path, "w", encoding="utf-8") as f:
        for row in rows:
            f.write(json.dumps(row, ensure_ascii=False) + "\n")


def write_json(path: Path, obj) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(obj, indent=2, ensure_ascii=False), encoding="utf-8")


def load_split(dataset: str, split: str) -> list[dict]:
    return read_jsonl(PROCESSED_DIR / dataset / f"{split}.jsonl")


def load_labels(dataset: str) -> dict[str, str]:
    """Ordered mapping label name -> description."""
    return json.loads((PROCESSED_DIR / dataset / "labels.json").read_text(encoding="utf-8"))


def load_llm_labels(dataset: str, model: str) -> dict[str, str]:
    """id -> label predicted by an LLM labeler run (see llm_label.py). Invalid/failed rows are skipped."""
    path = OUTPUTS_DIR / "llm_labels" / dataset / f"{model}.jsonl"
    if not path.exists():
        raise FileNotFoundError(f"No LLM labels at {path}. Run src/llm_label.py first.")
    return {r["id"]: r["pred"] for r in read_jsonl(path) if r.get("pred")}


def load_training_rows(dataset: str, split: str, label_source: str) -> list[dict]:
    """Rows of a train/dev split, with labels from humans or from an LLM labeler run.

    label_source: "human", or an LLM run name such as "opus" (outputs/llm_labels/<dataset>/opus.jsonl).
    Rows the LLM did not label are dropped.
    """
    rows = load_split(dataset, split)
    if label_source == "human":
        return rows
    llm = load_llm_labels(dataset, label_source)
    kept = [{**r, "label": llm[r["id"]]} for r in rows if r["id"] in llm]
    if len(kept) < len(rows):
        print(f"[{split}] {len(rows) - len(kept)} rows have no {label_source} label and were dropped")
    return kept


def expected_calibration_error(confidences: np.ndarray, correct: np.ndarray, n_bins: int = 15) -> float:
    bins = np.linspace(0.0, 1.0, n_bins + 1)
    ece = 0.0
    for lo, hi in zip(bins[:-1], bins[1:]):
        mask = (confidences > lo) & (confidences <= hi)
        if mask.any():
            ece += mask.mean() * abs(correct[mask].mean() - confidences[mask].mean())
    return float(ece)


def evaluate(gold: list[str], pred: list[str], confidences: list[float] | None = None,
             parent_of=None) -> dict:
    """Accuracy / macro-F1, plus calibration and coverage when confidences are given.

    parent_of: optional function label -> coarse label (e.g. ABCD flow) for a coarse-level accuracy.
    """
    gold_a, pred_a = np.array(gold), np.array(pred)
    correct = gold_a == pred_a
    out = {
        "n": len(gold),
        "accuracy": float(accuracy_score(gold_a, pred_a)),
        "macro_f1": float(f1_score(gold_a, pred_a, average="macro", zero_division=0)),
    }
    if parent_of is not None:
        out["coarse_accuracy"] = float(np.mean([parent_of(g) == parent_of(p) for g, p in zip(gold, pred)]))
    if confidences is not None:
        conf = np.asarray(confidences, dtype=float)
        out["ece"] = expected_calibration_error(conf, correct)
        out["coverage"] = []
        for t in CONFIDENCE_THRESHOLDS:
            covered = conf >= t
            out["coverage"].append({
                "threshold": t,
                "coverage": float(covered.mean()),
                "accuracy_on_covered": float(correct[covered].mean()) if covered.any() else None,
            })
    return out


def abcd_flow(label: str) -> str:
    return label.split(".", 1)[0]


def parent_fn(dataset: str):
    return abcd_flow if dataset == "abcd" else None
