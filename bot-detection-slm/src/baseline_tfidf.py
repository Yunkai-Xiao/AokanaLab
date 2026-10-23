"""Baseline from the dataset README: char 1-4-gram TF-IDF + logistic regression, one model per task.

The turn model reads the target message only; the conv model reads the customer messages (the conv prompt has
nothing else). The `full` variant gives the turn model the whole prompt (context + target), to show how much
context helps a bag-of-n-grams model.

Usage:
  python src/baseline_tfidf.py                 # README baseline
  python src/baseline_tfidf.py --input full    # whole prompt for the turn task
"""
from __future__ import annotations

import argparse
import time

import numpy as np
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.linear_model import LogisticRegression

from common import (EVAL_SPLITS, OUTPUTS_DIR, TASKS, customer_messages, evaluate_split, format_row, load_rows,
                    target_message, write_json, write_jsonl)


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--input", choices=("target", "full"), default="target")
    ap.add_argument("--max-features", type=int, default=2_000_000)
    ap.add_argument("--C", type=float, default=4.0)
    args = ap.parse_args()

    views = {"turn": target_message if args.input == "target" else (lambda t: t), "conv": customer_messages}
    train = load_rows("train")
    models, n_features = {}, {}
    for task in TASKS:
        t0 = time.time()
        rows = [r for r in train if r["task"] == task]
        vec = TfidfVectorizer(analyzer="char", ngram_range=(1, 4), sublinear_tf=True, min_df=3,
                              max_features=args.max_features, lowercase=False, dtype="float32")
        X = vec.fit_transform([views[task](r["text"]) for r in rows])
        clf = LogisticRegression(C=args.C, max_iter=2000, solver="liblinear")
        clf.fit(X, [r["label"] for r in rows])
        models[task], n_features[task] = (vec, clf), int(X.shape[1])
        print(f"{task}: fit on {len(rows):,} rows, {X.shape[1]:,} features in {time.time() - t0:.0f}s", flush=True)

    run = f"tfidf_char14__{args.input}"
    results = {}
    for split in EVAL_SPLITS:
        rows = load_rows(split)
        scores = np.zeros(len(rows))
        for task, (vec, clf) in models.items():
            idx = [i for i, r in enumerate(rows) if r["task"] == task]
            if idx:
                scores[idx] = clf.predict_proba(vec.transform([views[task](rows[i]["text"]) for i in idx]))[:, 1]
        results[split] = evaluate_split(rows, scores)
        write_jsonl(OUTPUTS_DIR / "runs" / run / "scores" / f"{split}.jsonl",
                    [{"id": r["id"], "label": r["label"], "score": float(s)} for r, s in zip(rows, scores)])
        print(format_row(split, results[split]), flush=True)
        for t, m in results[split].get("by_task", {}).items():
            print(format_row(f"  task={t}", {"overall": m}), flush=True)

    write_json(OUTPUTS_DIR / "runs" / run / "metrics.json",
               {"run": run, "input": args.input, "C": args.C, "n_features": n_features, "results": results})


if __name__ == "__main__":
    main()
