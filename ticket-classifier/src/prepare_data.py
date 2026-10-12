"""Build the experiment splits for BANKING77 and ABCD from the raw downloads.

Outputs data/processed/<dataset>/{train,train_full,dev,test,test_llm}.jsonl and labels.json.
  train      3,000 examples sampled from the training pool — the "tickets we can afford to label" set
  train_full the whole training pool (minus dev) with human labels — upper reference
  dev        500 examples for early stopping, temperature calibration and thresholds
  test       the official test set (human labels = ground truth)
  test_llm   ~1,000-example subset of test that the LLM baselines are also scored on

Usage: python src/prepare_data.py
"""
from __future__ import annotations

import gzip
import json
from collections import Counter

import pandas as pd
from sklearn.model_selection import train_test_split

from common import CONFIG_DIR, PROCESSED_DIR, RAW_DIR, write_json, write_jsonl

SEED = 42
TRAIN_SIZE = 3000
DEV_SIZE = 500
TEST_LLM_SIZE = 1000


def stratified_sample(rows: list[dict], size: int, seed: int = SEED) -> tuple[list[dict], list[dict]]:
    """Return (sample, rest). Stratified by label when every label has at least 2 rows."""
    if size >= len(rows):
        return rows, []
    y = [r["label"] for r in rows]
    stratify = y if min(Counter(y).values()) >= 2 else None
    sample, rest = train_test_split(rows, train_size=size, random_state=seed, stratify=stratify)
    return sample, rest


def save(dataset: str, splits: dict[str, list[dict]], labels: dict[str, str]) -> None:
    out = PROCESSED_DIR / dataset
    for name, rows in splits.items():
        write_jsonl(out / f"{name}.jsonl", rows)
    write_json(out / "labels.json", labels)
    sizes = ", ".join(f"{k}={len(v)}" for k, v in splits.items())
    print(f"{dataset}: {len(labels)} labels; {sizes}")


def prepare_banking77() -> None:
    raw = RAW_DIR / "banking77"
    train_df = pd.read_csv(raw / "train.csv")
    test_df = pd.read_csv(raw / "test.csv")
    pool = [{"id": f"b77-train-{i}", "text": t, "label": c} for i, (t, c) in enumerate(zip(train_df.text, train_df.category))]
    test = [{"id": f"b77-test-{i}", "text": t, "label": c} for i, (t, c) in enumerate(zip(test_df.text, test_df.category))]

    dev, pool_rest = stratified_sample(pool, DEV_SIZE)
    train, _ = stratified_sample(pool_rest, TRAIN_SIZE)
    test_llm, _ = stratified_sample(test, TEST_LLM_SIZE)

    # BANKING77 ships no label descriptions; the labeler only sees a readable form of each name.
    labels = {name: name.replace("_", " ") for name in sorted(train_df.category.unique())}
    save("banking77", {"train": train, "train_full": pool_rest, "dev": dev, "test": test, "test_llm": test_llm}, labels)


def abcd_label(scenario: dict) -> str:
    flow, sub = scenario["flow"], scenario["subflow"]
    if flow == "single_item_query":          # 32 per-product FAQ variants -> one intent
        sub = "product_question"
    elif flow == "storewide_query":          # e.g. timing_1..timing_4 -> timing
        sub = sub.rsplit("_", 1)[0]
    elif sub == "status_delivery_date":      # 2 examples in train; same intent as delivery_time
        sub = "status_delivery_time"
    return f"{flow}.{sub}"


def abcd_text(convo: dict) -> str:
    turns = [(spk, utt) for spk, utt in convo["original"] if spk in ("customer", "agent")]
    return "\n".join(f"{spk.capitalize()}: {utt}" for spk, utt in turns)


def prepare_abcd() -> None:
    with gzip.open(RAW_DIR / "abcd" / "abcd_v1.1.json.gz", "rt", encoding="utf-8") as f:
        data = json.load(f)
    descriptions = json.loads((CONFIG_DIR / "abcd_labels.json").read_text(encoding="utf-8"))["labels"]

    def rows(split: str) -> list[dict]:
        return [{"id": f"abcd-{c['convo_id']}", "text": abcd_text(c), "label": abcd_label(c["scenario"])}
                for c in data[split]]

    pool, dev_all, test = rows("train"), rows("dev"), rows("test")
    unknown = {r["label"] for r in pool + dev_all + test} - set(descriptions)
    if unknown:
        raise ValueError(f"Labels missing from config/abcd_labels.json: {sorted(unknown)}")

    train, _ = stratified_sample(pool, TRAIN_SIZE)
    dev, _ = stratified_sample(dev_all, DEV_SIZE)
    labels = {name: descriptions[name] for name in sorted(descriptions)}
    # The official ABCD test set (1,004) is small enough to use whole for the LLM baselines.
    save("abcd", {"train": train, "train_full": pool, "dev": dev, "test": test, "test_llm": test}, labels)


if __name__ == "__main__":
    prepare_banking77()
    prepare_abcd()
