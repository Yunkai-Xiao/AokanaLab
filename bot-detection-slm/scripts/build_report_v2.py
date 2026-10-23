"""Numbers, curves and examples for the v2 HTML report -> outputs/v2/report_data.json, then fills
report/v2/template.html into report/v2/index.html.

Reads each run's per-example scores, adds bootstrap 95% intervals (resampling AI and human rows separately), ROC
curves on a log-FPR grid, AUROC per mode / tier / generator family, the training curve, and a few
example rows per mode with both models' scores.

Usage: python scripts/build_report_v2.py               # ~10 min (bootstrap)
       python scripts/build_report_v2.py --html-only   # refill the template from the saved report_data.json
"""
from __future__ import annotations

import json
import sys
from pathlib import Path

import numpy as np
from sklearn.metrics import roc_curve

sys.path.insert(0, str(Path(__file__).resolve().parent.parent / "src"))
from common import (EVAL_SPLITS, OUTPUTS_DIR, ROOT, TASKS, breakdown, customer_messages, detection_metrics,  # noqa: E402
                    load_rows, read_jsonl, target_message, write_json)

RUNS = ("tfidf_char14__target", "tfidf_char14__full", "q2b_full")
SLM = "q2b_full"
FPR_GRID = np.logspace(-4, 0, 81)
N_BOOT = 1000
# Not agent_family: gen_dialogues.py assigns an agent model to every dialogue, but only full_ai uses it.
GROUP_KEYS = ("mode", "tier", "family")

# Example rows shown in the report, all from the in-distribution test splits.
EXAMPLES = [
    {"mode": "single_turn", "split": "test_id", "ids": ["abcd:2368#2|human", "abcd:2368#2|ai"],
     "note": "A persona-tier AI writes the customer's next turn in a casual, impatient style. Both models get it right."},
    {"mode": "single_turn", "split": "test_id",
     "ids": ["tm3:dlg-f6843403-420d-4602-8574-b98c06e716e8#6|human", "tm3:dlg-f6843403-420d-4602-8574-b98c06e716e8#6|ai"],
     "note": "A miss: a two-word AI reply is indistinguishable from a terse human one. The 2B model scores it below zero."},
    {"mode": "rewrite_customer", "split": "test_id_conv",
     "ids": ["real:multidogo:acs-16c84314-dc19-4a4f-8e91-1d54a8e8c1fc-1",
             "rewrite_customer:multidogo:acs-16c84314-dc19-4a4f-8e91-1d54a8e8c1fc-1"],
     "note": "Every customer turn is rewritten with the same intent and facts; the agent turns stay real."},
    {"mode": "takeover", "split": "test_id_conv",
     "ids": ["real:multidogo:acs-7c0839b6-efe3-4642-b774-e66800e0b6f2-2",
             "takeover:multidogo:acs-7c0839b6-efe3-4642-b774-e66800e0b6f2-2"],
     "note": "The real customer types the first six messages; the AI takes over from message 7."},
    {"mode": "takeover", "split": "test_id_conv",
     "ids": ["real:multidogo:acs-f4871593-df92-42f6-9ceb-57ac345fcc1b-2",
             "takeover:multidogo:acs-f4871593-df92-42f6-9ceb-57ac345fcc1b-2"],
     "note": "Label noise: the AI took over after message 8, so the conv input is identical to the real one but labelled ai."},
    {"mode": "full_ai", "split": "test_id_conv", "ids": ["real:abcd:987", "full_ai:abcd:987"],
     "note": "A customer simulator and an agent simulator talk from scratch, with the goal taken from the real dialogue. "
             "The simulated customer invents a membership number."},
]


def roc_points(labels: np.ndarray, scores: np.ndarray) -> list[list[float]]:
    fpr, tpr, _ = roc_curve(labels, scores)
    return [[float(f), float(np.interp(f, fpr, tpr))] for f in FPR_GRID]


def boot_ci(labels: np.ndarray, scores: np.ndarray, seed: int = 0) -> dict:
    """95% percentile intervals for AUROC and recall at 1% / 0.1% FPR, resampling each class separately."""
    rng = np.random.default_rng(seed)
    pos, neg = scores[labels == 1], scores[labels == 0]
    y = np.r_[np.ones(len(pos)), np.zeros(len(neg))]
    out = {"auroc": [], "recall@0.01fpr": [], "recall@0.001fpr": []}
    for _ in range(N_BOOT):
        s = np.r_[pos[rng.integers(0, len(pos), len(pos))], neg[rng.integers(0, len(neg), len(neg))]]
        fpr, tpr, _ = roc_curve(y, s)
        out["auroc"].append(np.trapezoid(tpr, fpr))
        for p in (0.01, 0.001):
            out[f"recall@{p:g}fpr"].append(tpr[fpr <= p].max())
    return {k: [float(np.percentile(v, 2.5)), float(np.percentile(v, 97.5))] for k, v in out.items()}


def scores_of(run: str, split: str) -> dict[str, float]:
    """Per-example score by id: the logit for SLM runs, P(ai) for TF-IDF (same ranking, no ties)."""
    return {r["id"]: r.get("logit", r["score"]) for r in read_jsonl(OUTPUTS_DIR / "runs" / run / "scores" / f"{split}.jsonl")}


def metrics_block(rows: list[dict], scores: np.ndarray, threshold: float) -> dict:
    labels = np.array([r["label"] for r in rows])
    out = {"overall": detection_metrics(labels, scores, threshold), "ci": boot_ci(labels, scores),
           "roc": roc_points(labels, scores)}
    for key in GROUP_KEYS:
        if len({r.get(key) for r in rows if r["label"] == 1}) > 1:
            out[f"by_{key}"] = breakdown(rows, scores, key)
    return out


def example_text(row: dict) -> dict:
    if row["task"] == "conv":
        return {"customer": customer_messages(row["text"]).split("\n")}
    ctx = row["text"].split("Conversation so far:\n", 1)[1].split("\n\nTARGET customer message:", 1)[0]
    return {"context": ctx.split("\n"), "target": target_message(row["text"])}


def identical_takeovers(rows: list[dict]) -> dict:
    """Conv takeover rows whose 8 customer messages equal those of their real twin (takeover after message 8)."""
    real = {r["id"].split(":", 1)[1]: customer_messages(r["text"]) for r in rows if r["mode"] == "real"}
    twins = [r for r in rows if r["mode"] == "takeover" and r["id"].split(":", 1)[1] in real]
    same = [r["id"] for r in twins if customer_messages(r["text"]) == real[r["id"].split(":", 1)[1]]]
    return {"takeover": sum(r["mode"] == "takeover" for r in rows), "with_twin": len(twins), "identical": same}


def fill_template(data: dict) -> None:
    template = (ROOT / "report" / "v2" / "template.html").read_text(encoding="utf-8")
    html = template.replace("/*__REPORT_DATA__*/null", json.dumps(data, separators=(",", ":")))
    head = ('<!doctype html>\n<html lang="en">\n<meta charset="utf-8">\n'
            '<meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover">\n')
    (ROOT / "report" / "v2" / "index.html").write_text(head + html, encoding="utf-8")
    print("wrote", ROOT / "report" / "v2" / "index.html")


def main() -> None:
    if "--html-only" in sys.argv:
        fill_template(json.loads((OUTPUTS_DIR / "report_data.json").read_text(encoding="utf-8")))
        return
    data = {"runs": list(RUNS), "primary": SLM, "splits": {}, "results": {}, "examples": [], "label_noise": {}}
    for split in EVAL_SPLITS:
        rows = load_rows(split)
        labels = np.array([r["label"] for r in rows])
        modes = {}
        for r in rows:
            modes.setdefault(r["mode"], [0, 0])[r["label"]] += 1
        data["splits"][split] = {"n": len(rows), "n_ai": int(labels.sum()), "tasks": sorted({r["task"] for r in rows}),
                                 "modes": {m: {"human": c[0], "ai": c[1]} for m, c in modes.items()}}
        # val mixes both tasks: report each task as its own row ("val:turn", "val:conv")
        parts = [(f"{split}:{t}", [i for i, r in enumerate(rows) if r["task"] == t]) for t in TASKS] \
            if split == "val" else [(split, list(range(len(rows))))]
        for run in RUNS:
            sc = scores_of(run, split)
            for name, idx in parts:
                sub = [rows[i] for i in idx]
                data["results"].setdefault(name, {})[run] = metrics_block(
                    sub, np.array([sc[r["id"]] for r in sub]), threshold=0.0 if run == SLM else 0.5)
        if split.endswith("_conv"):
            noise = identical_takeovers(rows)
            sc = scores_of(SLM, split)
            ids = set(noise["identical"])
            twins_logit = [sc[r["id"]] for r in rows if r["mode"] == "takeover" and r["id"] not in ids]
            data["label_noise"][split] = {"takeover": noise["takeover"], "with_twin": noise["with_twin"],
                                          "identical": len(ids),
                                          "mean_logit_identical": float(np.mean([sc[i] for i in ids])) if ids else None,
                                          "mean_logit_other": float(np.mean(twins_logit))}
        for ex in EXAMPLES:
            if ex["split"] != split:
                continue
            by_id = {r["id"]: r for r in rows}
            scores = {run: scores_of(run, split) for run in ("tfidf_char14__target", SLM)}
            data["examples"].append({**ex, "rows": [
                {"id": i, "label": by_id[i]["label"], "mode": by_id[i]["mode"], "task": by_id[i]["task"],
                 "tier": by_id[i]["tier"], "model": by_id[i]["model"], "family": by_id[i]["family"],
                 "agent_family": by_id[i].get("agent_family"), **example_text(by_id[i]),
                 "slm_logit": scores[SLM][i], "tfidf_p": scores["tfidf_char14__target"][i]} for i in ex["ids"]]})
        print(split, {run: round(data["results"][parts[0][0]][run]["overall"]["auroc"], 4) for run in RUNS}, flush=True)
    data["examples"].sort(key=lambda e: [x["mode"] for x in EXAMPLES].index(e["mode"]))

    run_dir = OUTPUTS_DIR / "runs" / SLM
    log = read_jsonl(run_dir / "train_log.jsonl")
    data["train"] = {"args": json.loads((run_dir / "args.json").read_text()),
                     "summary": json.loads((run_dir / "train_summary.json").read_text()),
                     "val": [[r["step"], r["val_auroc_by_task"]["turn"], r["val_auroc_by_task"]["conv"], r["val_loss"]]
                             for r in log if "val_auroc" in r],
                     "loss": [[r["step"], r["loss"]] for r in log if "loss" in r]}

    write_json(OUTPUTS_DIR / "report_data.json", data)
    fill_template(data)


if __name__ == "__main__":
    main()
