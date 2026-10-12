"""Cheap baselines: majority class and TF-IDF + logistic regression.

Usage:
  python src/baseline_tfidf.py --dataset banking77 --labels human
  python src/baseline_tfidf.py --dataset abcd --labels opus --train-split train
"""
from __future__ import annotations

import argparse
from collections import Counter

from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.linear_model import LogisticRegression

from common import DATASETS, OUTPUTS_DIR, evaluate, load_split, load_training_rows, parent_fn, write_json


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--dataset", choices=DATASETS, required=True)
    ap.add_argument("--labels", default="human", help='"human" or an LLM labeler run name, e.g. "opus"')
    ap.add_argument("--train-split", default="train", choices=("train", "train_full"))
    args = ap.parse_args()

    train = load_training_rows(args.dataset, args.train_split, args.labels)
    test = load_split(args.dataset, "test")
    test_llm_ids = {r["id"] for r in load_split(args.dataset, "test_llm")}
    gold = [r["label"] for r in test]
    parent = parent_fn(args.dataset)

    majority = Counter(r["label"] for r in train).most_common(1)[0][0]
    results = {"majority": {"test": evaluate(gold, [majority] * len(test), parent_of=parent)}}

    vec = TfidfVectorizer(ngram_range=(1, 2), sublinear_tf=True, min_df=1)
    clf = LogisticRegression(C=10, max_iter=3000)
    clf.fit(vec.fit_transform([r["text"] for r in train]), [r["label"] for r in train])
    proba = clf.predict_proba(vec.transform([r["text"] for r in test]))
    pred = [clf.classes_[i] for i in proba.argmax(1)]
    conf = proba.max(1).tolist()

    sub = [i for i, r in enumerate(test) if r["id"] in test_llm_ids]
    results["tfidf_logreg"] = {
        "test": evaluate(gold, pred, conf, parent_of=parent),
        "test_llm": evaluate([gold[i] for i in sub], [pred[i] for i in sub], [conf[i] for i in sub], parent_of=parent),
    }

    run = f"tfidf__{args.labels}__{args.train_split}"
    write_json(OUTPUTS_DIR / "runs" / args.dataset / run / "metrics.json",
               {"run": run, "dataset": args.dataset, "labels": args.labels, "train_split": args.train_split,
                "n_train": len(train), **results})
    for name, res in results.items():
        t = res["test"]
        print(f"{args.dataset} {name:13s} labels={args.labels:6s} n_train={len(train):5d} "
              f"acc={t['accuracy']:.4f} macroF1={t['macro_f1']:.4f}" + (f" ECE={t['ece']:.4f}" if "ece" in t else ""))


if __name__ == "__main__":
    main()
