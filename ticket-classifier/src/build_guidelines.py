"""Build labeling guidelines (description + 2 example messages per label) for the v2 labeling prompt.

Examples come from the training pool but outside the 3,000-row train split and the dev split, so the teacher
never sees the rows it is scored on. Writes data/processed/<dataset>/guidelines.json.

Usage: python src/build_guidelines.py
"""
from __future__ import annotations

import json
import random

from common import CONFIG_DIR, DATASETS, PROCESSED_DIR, load_split, write_json

EXAMPLES_PER_LABEL = 2
MAX_EXAMPLE_CHARS = 220
SEED = 7


def example_text(dataset: str, text: str) -> str:
    if dataset == "abcd":  # the customer's opening turns carry the intent; agent turns add length, not signal
        customer = [ln.removeprefix("Customer: ") for ln in text.splitlines() if ln.startswith("Customer: ")]
        text = " / ".join(customer[:3])
    return text[:MAX_EXAMPLE_CHARS]


def build(dataset: str) -> None:
    descriptions = json.loads((CONFIG_DIR / f"{dataset}_labels.json").read_text(encoding="utf-8"))["labels"]
    excluded = {r["id"] for split in ("train", "dev") for r in load_split(dataset, split)}
    pool: dict[str, list[dict]] = {}
    for r in load_split(dataset, "train_full"):
        if r["id"] not in excluded:
            pool.setdefault(r["label"], []).append(r)

    rng = random.Random(SEED)
    guidelines = {}
    for label, desc in sorted(descriptions.items()):
        candidates = pool.get(label, [])
        picks = rng.sample(candidates, min(EXAMPLES_PER_LABEL, len(candidates)))
        guidelines[label] = {
            "description": desc,
            "examples": [example_text(dataset, r["text"]) for r in picks],
            "example_ids": [r["id"] for r in picks],
        }
    write_json(PROCESSED_DIR / dataset / "guidelines.json", guidelines)
    missing = [k for k, v in guidelines.items() if len(v["examples"]) < EXAMPLES_PER_LABEL]
    print(f"{dataset}: {len(guidelines)} labels" + (f"; fewer than {EXAMPLES_PER_LABEL} examples for {missing}" if missing else ""))


if __name__ == "__main__":
    for ds in DATASETS:
        build(ds)
