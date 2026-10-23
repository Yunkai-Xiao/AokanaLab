"""Shared paths, I/O, data loading and detection metrics."""
from __future__ import annotations

import json
import re
from pathlib import Path

import numpy as np
from sklearn.metrics import roc_auc_score, roc_curve

ROOT = Path(__file__).resolve().parent.parent
DATA_DIR = ROOT / "data" / "botdet-v2" / "dataset_v2"
OUTPUTS_DIR = ROOT / "outputs" / "v2"  # outputs/runs, report.md etc. at the top level are the v1 results

TASKS = ("turn", "conv")
# Round-1 turn splits, then round-2 dialogue splits for each task.
TEST_SPLITS = (("test_id", "test_heldout_model", "test_heldout_source", "test_external")
               + tuple(f"{s}_{t}" for t in ("dlgturn", "conv")
                       for s in ("test_id", "test_heldout_model", "test_heldout_source")))
EVAL_SPLITS = ("val",) + TEST_SPLITS
FPR_POINTS = (0.001, 0.01, 0.05)

TARGET_START = "TARGET customer message:\n"
TARGET_END = "\n\nWas the TARGET message"
CUSTOMER_START = "Customer messages in order:\n"
CUSTOMER_END = "\n\nIs the CUSTOMER"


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


def target_message(text: str) -> str:
    """The TARGET customer message from a turn-task prompt (the part the baseline sees)."""
    start = text.index(TARGET_START) + len(TARGET_START)
    end = text.index(TARGET_END, start)
    return text[start:end]


def customer_messages(text: str) -> str:
    """The customer messages of a conv-task prompt, without their [n] numbering."""
    start = text.index(CUSTOMER_START) + len(CUSTOMER_START)
    end = text.index(CUSTOMER_END, start)
    return re.sub(r"^\[\d+\] ", "", text[start:end], flags=re.MULTILINE)


def load_sft(split: str) -> list[dict]:
    return read_jsonl(DATA_DIR / "sft" / f"{split}.jsonl")


def load_meta(split: str) -> list[dict]:
    """meta rows (label 1 = AI). Round-1 test files have no task/mode, so they get turn / single_turn."""
    rows = read_jsonl(DATA_DIR / "meta" / f"{split}.jsonl")
    for r in rows:
        r.setdefault("task", "turn")
        r.setdefault("mode", "single_turn")
    return rows


def load_rows(split: str) -> list[dict]:
    """meta rows joined with the user prompt of their sft row as `text`."""
    sft, meta = load_sft(split), load_meta(split)
    assert len(sft) == len(meta), f"{split}: {len(sft)} sft rows vs {len(meta)} meta rows"
    for s, m in zip(sft, meta):
        assert s["id"] == m["id"], f"{split}: id mismatch {s['id']} vs {m['id']}"
        m["text"] = s["messages"][1]["content"]
    return meta


def recall_at_fpr(labels: np.ndarray, scores: np.ndarray, fpr_target: float) -> float:
    """Highest recall (TPR) whose FPR does not exceed fpr_target."""
    fpr, tpr, _ = roc_curve(labels, scores)
    ok = fpr <= fpr_target
    return float(tpr[ok].max()) if ok.any() else 0.0


def detection_metrics(labels, scores, threshold: float = 0.5) -> dict:
    """AUROC, recall at FPR_POINTS and accuracy at `threshold` (0.5 for probabilities, 0.0 for logits)."""
    labels = np.asarray(labels)
    scores = np.asarray(scores, dtype=np.float64)
    out = {"n": int(len(labels)), "n_ai": int(labels.sum())}
    if 0 < labels.sum() < len(labels):
        out["auroc"] = float(roc_auc_score(labels, scores))
        for p in FPR_POINTS:
            out[f"recall@{p:g}fpr"] = recall_at_fpr(labels, scores, p)
    out["acc@0.5"] = float(((scores >= threshold) == labels.astype(bool)).mean())
    return out


def breakdown(rows: list[dict], scores, key: str, min_n: int = 50) -> dict:
    """AUROC of each AI group (by meta `key`, e.g. tier or family) against all humans in the split.

    Human rows have no tier/family, so every group is scored against the same human pool.
    """
    scores = np.asarray(scores, dtype=np.float64)
    labels = np.array([r["label"] for r in rows])
    human = scores[labels == 0]
    groups: dict[str, list[int]] = {}
    for i, r in enumerate(rows):
        if r["label"] == 1:
            groups.setdefault(str(r.get(key)), []).append(i)
    out = {}
    for g, idx in sorted(groups.items()):
        if len(idx) < min_n or len(human) == 0:
            continue
        ai = scores[idx]
        y = np.r_[np.zeros(len(human)), np.ones(len(ai))]
        out[g] = {"n_ai": len(idx), "auroc": float(roc_auc_score(y, np.r_[human, ai]))}
    return out


def evaluate_split(rows: list[dict], scores, threshold: float = 0.5) -> dict:
    """Overall metrics and per-tier/family AUROC; per-task metrics and per-mode AUROC when a split mixes them."""
    labels = [r["label"] for r in rows]
    out = {"overall": detection_metrics(labels, scores, threshold),
           "by_tier": breakdown(rows, scores, "tier"),
           "by_family": breakdown(rows, scores, "family")}
    tasks = sorted({r.get("task") for r in rows})
    if len(tasks) > 1:
        scores = np.asarray(scores, dtype=np.float64)
        out["by_task"] = {}
        for t in tasks:
            idx = [i for i, r in enumerate(rows) if r["task"] == t]
            out["by_task"][t] = detection_metrics([labels[i] for i in idx], scores[idx], threshold)
    if len({r.get("mode") for r in rows}) > 1:
        out["by_mode"] = breakdown(rows, scores, "mode")
    return out


def format_row(name: str, res: dict) -> str:
    o = res["overall"]
    if "auroc" not in o:
        return f"{name:22s} n={o['n']:6d} (single class)"
    return (f"{name:22s} n={o['n']:6d} AUROC={o['auroc']:.4f} "
            f"R@0.1%={o['recall@0.001fpr']:.3f} R@1%={o['recall@0.01fpr']:.3f} R@5%={o['recall@0.05fpr']:.3f}")
