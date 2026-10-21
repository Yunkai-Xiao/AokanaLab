"""Baseline from the dataset README: char 1-4-gram TF-IDF + logistic regression on the target message only.

Also trains a variant that sees the whole prompt (context + target), to show how much context helps a
bag-of-n-grams model.

Usage:
  python src/baseline_tfidf.py                 # target message only (the README baseline)
  python src/baseline_tfidf.py --input full    # whole cls text
"""
from __future__ import annotations

import argparse
import time

from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.linear_model import LogisticRegression

from common import EVAL_SPLITS, OUTPUTS_DIR, evaluate_split, format_row, load_cls, target_message, write_json, write_jsonl


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--input", choices=("target", "full"), default="target")
    ap.add_argument("--max-features", type=int, default=2_000_000)
    ap.add_argument("--C", type=float, default=4.0)
    args = ap.parse_args()

    view = target_message if args.input == "target" else (lambda t: t)
    t0 = time.time()
    train = load_cls("train")
    vec = TfidfVectorizer(analyzer="char", ngram_range=(1, 4), sublinear_tf=True, min_df=3,
                          max_features=args.max_features, lowercase=False, dtype="float32")
    X = vec.fit_transform([view(r["text"]) for r in train])
    clf = LogisticRegression(C=args.C, max_iter=2000, solver="liblinear")
    clf.fit(X, [r["label"] for r in train])
    print(f"fit on {len(train):,} rows, {X.shape[1]:,} features in {time.time() - t0:.0f}s")

    run = f"tfidf_char14__{args.input}"
    results = {}
    for split in EVAL_SPLITS:
        rows = load_cls(split)
        scores = clf.predict_proba(vec.transform([view(r["text"]) for r in rows]))[:, 1]
        results[split] = evaluate_split(rows, scores)
        write_jsonl(OUTPUTS_DIR / "runs" / run / "scores" / f"{split}.jsonl",
                    [{"id": r["id"], "label": r["label"], "score": float(s)} for r, s in zip(rows, scores)])
        print(format_row(split, results[split]))

    write_json(OUTPUTS_DIR / "runs" / run / "metrics.json",
               {"run": run, "input": args.input, "C": args.C, "n_features": int(X.shape[1]), "results": results})


if __name__ == "__main__":
    main()
