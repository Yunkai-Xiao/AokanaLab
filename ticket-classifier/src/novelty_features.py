"""New-issue detection, step 1: train a student without some intents and dump per-ticket features.

The held-out intents play the part of complaint types that did not exist when the model was trained. The student
is trained on the Opus labels of the remaining intents, exactly like the production student, and every ticket gets:
  logits     the student's raw scores over the known intents (confidence and energy scores come from these)
  clf_emb    the student's own representation (input of its classification layer)
  gen_emb    a general-purpose sentence embedding that never saw the intent labels (shared across runs)

Pools (column "pool" in the output):
  memory      training rows: the reference set for nearest-neighbor distances
  calib       dev rows of known intents (human labels): thresholds are set here
  test_known  test rows of known intents: the normal traffic in the simulated stream
  novel       every row (train_full, dev, test) of a held-out intent: the new complaint type

Usage:
  python src/novelty_features.py --dataset banking77 --backend bert --holdout-seed 0
  python src/novelty_features.py --dataset banking77 --backend tfidf --holdout-seed 0   # CPU-only smoke test

Writes outputs/novelty/<dataset>/<backend>__holdout<seed>/features.npz and meta.json.
"""
from __future__ import annotations

import argparse
import random
import time
from collections import Counter

import numpy as np

from common import DATASETS, OUTPUTS_DIR, ROOT, load_labels, load_llm_labels, load_split, write_json

NOVELTY_DIR = OUTPUTS_DIR / "novelty"
DEFAULT_N_HOLDOUT = {"banking77": 8, "abcd": 6}
MIN_NOVEL_ROWS = 60  # a held-out intent needs enough rows to ramp up in the simulated stream
TEACHER = "opus-v2-medium"
GEN_MODEL = "BAAI/bge-base-en-v1.5"


def customer_text(dataset: str, text: str) -> str:
    """What the customer said. For ABCD the agent's turns are boilerplate that would dominate any clustering."""
    if dataset != "abcd":
        return text
    return "\n".join(ln.removeprefix("Customer: ") for ln in text.splitlines() if ln.startswith("Customer: "))


def pick_holdout(dataset: str, seed: int, n: int) -> list[str]:
    counts = Counter(r["label"] for split in ("train_full", "dev", "test") for r in load_split(dataset, split))
    eligible = sorted(lab for lab in load_labels(dataset) if counts[lab] >= MIN_NOVEL_ROWS)
    return sorted(random.Random(seed).sample(eligible, n))


def build_pools(dataset: str, holdout: set[str]) -> tuple[list[dict], list[dict]]:
    """(rows with pool/gold/train_label, dev rows for early stopping with teacher labels)."""
    teacher = load_llm_labels(dataset, TEACHER)
    rows = []
    for r in load_split(dataset, "train_full"):
        if r["label"] in holdout:
            rows.append({**r, "pool": "novel", "gold": r["label"]})
        elif r["id"] in teacher and teacher[r["id"]] not in holdout:
            rows.append({**r, "pool": "memory", "gold": r["label"], "train_label": teacher[r["id"]]})
    dev_es = []
    for r in load_split(dataset, "dev"):
        if r["label"] in holdout:
            rows.append({**r, "pool": "novel", "gold": r["label"]})
            continue
        rows.append({**r, "pool": "calib", "gold": r["label"]})
        if r["id"] in teacher and teacher[r["id"]] not in holdout:
            dev_es.append({**r, "label": teacher[r["id"]]})
    for r in load_split(dataset, "test"):
        rows.append({**r, "pool": "novel" if r["label"] in holdout else "test_known", "gold": r["label"]})
    return rows, dev_es


# ---------------------------------------------------------------------------------------------- general embedding

def general_embeddings(dataset: str, rows: list[dict], backend: str) -> np.ndarray:
    """Label-free sentence embeddings, cached per dataset (they do not depend on the held-out intents)."""
    tag = "tfidf-lsa" if backend == "tfidf" else GEN_MODEL.split("/")[-1]
    cache = NOVELTY_DIR / dataset / f"gen_emb__{tag}.npz"
    if cache.exists():
        z = np.load(cache, allow_pickle=False)
        index = {i: k for k, i in enumerate(z["ids"])}
        if all(r["id"] in index for r in rows):
            return z["emb"][[index[r["id"]] for r in rows]].astype(np.float32)
    every = {r["id"]: r for split in ("train_full", "dev", "test") for r in load_split(dataset, split)}
    ids = sorted(every)
    texts = [customer_text(dataset, every[i]["text"]) for i in ids]
    start = time.perf_counter()
    emb = _lsa_embed(texts) if backend == "tfidf" else _bge_embed(texts, max_length=64 if dataset == "banking77" else 256)
    print(f"general embeddings ({tag}) for {len(ids)} rows in {time.perf_counter() - start:.0f}s")
    cache.parent.mkdir(parents=True, exist_ok=True)
    np.savez_compressed(cache, ids=np.array(ids), emb=emb.astype(np.float16))
    index = {i: k for k, i in enumerate(ids)}
    return emb[[index[r["id"]] for r in rows]].astype(np.float32)


def _lsa_embed(texts: list[str]) -> np.ndarray:
    from sklearn.decomposition import TruncatedSVD
    from sklearn.feature_extraction.text import TfidfVectorizer
    from sklearn.preprocessing import normalize
    x = TfidfVectorizer(ngram_range=(1, 2), min_df=2, sublinear_tf=True).fit_transform(texts)
    return normalize(TruncatedSVD(256, random_state=0).fit_transform(x))


def _bge_embed(texts: list[str], max_length: int, batch_size: int = 64) -> np.ndarray:
    import torch
    from transformers import AutoModel, AutoTokenizer
    device = "cuda" if torch.cuda.is_available() else "cpu"
    tok = AutoTokenizer.from_pretrained(GEN_MODEL)
    model = AutoModel.from_pretrained(GEN_MODEL).to(device).eval()
    out = []
    with torch.no_grad(), torch.autocast(device, dtype=torch.bfloat16, enabled=device == "cuda"):
        for i in range(0, len(texts), batch_size):
            batch = tok(texts[i:i + batch_size], padding=True, truncation=True, max_length=max_length,
                        return_tensors="pt").to(device)
            cls = model(**batch).last_hidden_state[:, 0].float()  # BGE uses the [CLS] vector
            out.append(torch.nn.functional.normalize(cls, dim=-1).cpu().numpy())
    return np.concatenate(out)


# ---------------------------------------------------------------------------------------------- students

def student_tfidf(rows: list[dict], known: list[str], args) -> tuple[np.ndarray, np.ndarray, float]:
    """TF-IDF + logistic regression: a CPU stand-in for the ModernBERT student, to test the pipeline."""
    from sklearn.decomposition import TruncatedSVD
    from sklearn.feature_extraction.text import TfidfVectorizer
    from sklearn.linear_model import LogisticRegression
    from sklearn.preprocessing import normalize
    train = [r for r in rows if r["pool"] == "memory"]
    vec = TfidfVectorizer(ngram_range=(1, 2), min_df=2, sublinear_tf=True)
    x_train = vec.fit_transform([r["text"] for r in train])
    clf = LogisticRegression(C=10, max_iter=2000).fit(x_train, [r["train_label"] for r in train])
    assert list(clf.classes_) == known
    x_all = vec.transform([r["text"] for r in rows])
    logits = clf.decision_function(x_all)
    svd = TruncatedSVD(256, random_state=0).fit(x_train)
    calib_idx = [i for i, r in enumerate(rows) if r["pool"] == "calib"][:300]
    temperature = fit_temperature_np(logits[calib_idx], np.array([known.index(rows[i]["gold"]) for i in calib_idx]))
    return logits.astype(np.float32), normalize(svd.transform(x_all)).astype(np.float32), temperature


def fit_temperature_np(logits: np.ndarray, labels: np.ndarray) -> float:
    from scipy.optimize import minimize_scalar
    from scipy.special import log_softmax

    def nll(log_t: float) -> float:
        return -log_softmax(logits / np.exp(log_t), axis=1)[np.arange(len(labels)), labels].mean()
    return float(np.exp(minimize_scalar(nll, bounds=(-4, 4), method="bounded").x))


def student_bert(rows: list[dict], dev_es: list[dict], known: list[str], args) -> tuple[np.ndarray, np.ndarray, float]:
    import shutil

    import torch
    from datasets import Dataset
    from transformers import (AutoModelForSequenceClassification, AutoTokenizer, DataCollatorWithPadding, Trainer,
                              TrainingArguments)

    from train_bert import DEFAULT_BATCH_SIZE, DEFAULT_MAX_LENGTH, fit_temperature

    max_length = DEFAULT_MAX_LENGTH[args.dataset]
    batch_size = DEFAULT_BATCH_SIZE[args.dataset]
    label2id = {name: i for i, name in enumerate(known)}
    tokenizer = AutoTokenizer.from_pretrained(args.model)
    model = AutoModelForSequenceClassification.from_pretrained(
        args.model, num_labels=len(known), id2label=dict(enumerate(known)), label2id=label2id)

    def to_dataset(texts: list[str], labels: list[str] | None = None) -> Dataset:
        cols = {"text": texts}
        if labels is not None:
            cols["label"] = [label2id[x] for x in labels]
        return Dataset.from_dict(cols).map(lambda b: tokenizer(b["text"], truncation=True, max_length=max_length),
                                           batched=True, remove_columns=["text"])

    train = [r for r in rows if r["pool"] == "memory"]
    ckpt_dir = ROOT / "models" / "checkpoints" / "novelty" / args.dataset / f"holdout{args.holdout_seed}"
    trainer = Trainer(
        model=model,
        args=TrainingArguments(
            output_dir=str(ckpt_dir), num_train_epochs=5, learning_rate=5e-5,
            per_device_train_batch_size=batch_size, gradient_accumulation_steps=max(1, 32 // batch_size),
            per_device_eval_batch_size=batch_size * 2, warmup_steps=0.1, weight_decay=0.01,
            eval_strategy="epoch", save_strategy="epoch", save_total_limit=1, load_best_model_at_end=True,
            metric_for_best_model="accuracy", bf16=torch.cuda.is_available(), logging_steps=50, report_to="none",
            dataloader_num_workers=0, seed=args.train_seed),
        train_dataset=to_dataset([r["text"] for r in train], [r["train_label"] for r in train]),
        eval_dataset=to_dataset([r["text"] for r in dev_es], [r["label"] for r in dev_es]),
        processing_class=tokenizer,
        data_collator=DataCollatorWithPadding(tokenizer),
        compute_metrics=lambda p: {"accuracy": float((p.predictions.argmax(-1) == p.label_ids).mean())},
    )
    trainer.train()

    # Logits plus the input of the classification layer, in one pass over every row.
    captured = []
    hook = trainer.model.classifier.register_forward_hook(lambda m, inp, out: captured.append(inp[0].float().cpu()))
    logits = trainer.predict(to_dataset([r["text"] for r in rows])).predictions.astype(np.float32)
    hook.remove()
    emb = torch.cat(captured).numpy()
    emb /= np.linalg.norm(emb, axis=1, keepdims=True) + 1e-12

    # Temperature from the first 300 known-intent dev rows with human labels (the reviewed sample, as in the study).
    calib_idx = [i for i, r in enumerate(rows) if r["pool"] == "calib"][:300]
    temperature = fit_temperature(logits[calib_idx], np.array([label2id[rows[i]["gold"]] for i in calib_idx]))
    shutil.rmtree(ckpt_dir, ignore_errors=True)
    return logits, emb.astype(np.float32), temperature


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--dataset", choices=DATASETS, required=True)
    ap.add_argument("--backend", choices=("bert", "tfidf"), default="bert")
    ap.add_argument("--holdout-seed", type=int, default=0)
    ap.add_argument("--n-holdout", type=int, default=None)
    ap.add_argument("--model", default="answerdotai/ModernBERT-base")
    ap.add_argument("--train-seed", type=int, default=42)
    args = ap.parse_args()

    n = args.n_holdout or DEFAULT_N_HOLDOUT[args.dataset]
    holdout = pick_holdout(args.dataset, args.holdout_seed, n)
    known = [lab for lab in load_labels(args.dataset) if lab not in holdout]
    rows, dev_es = build_pools(args.dataset, set(holdout))
    print(f"{args.dataset} holdout{args.holdout_seed}: held out {holdout}")
    print("pools:", dict(Counter(r["pool"] for r in rows)))

    start = time.perf_counter()
    if args.backend == "tfidf":
        logits, clf_emb, temperature = student_tfidf(rows, known, args)
    else:
        logits, clf_emb, temperature = student_bert(rows, dev_es, known, args)
    minutes = (time.perf_counter() - start) / 60
    gen_emb = general_embeddings(args.dataset, rows, args.backend)

    pred = np.array(known)[logits.argmax(1)]
    tk = np.array([r["pool"] == "test_known" for r in rows])
    acc = float((pred[tk] == np.array([r["gold"] for r in rows])[tk]).mean())
    print(f"student accuracy on known-intent test rows: {acc:.4f} (temperature {temperature:.3f}, {minutes:.1f} min)")

    out = NOVELTY_DIR / args.dataset / f"{args.backend}__holdout{args.holdout_seed}"
    out.mkdir(parents=True, exist_ok=True)
    np.savez_compressed(
        out / "features.npz",
        ids=np.array([r["id"] for r in rows]), pool=np.array([r["pool"] for r in rows]),
        gold=np.array([r["gold"] for r in rows]), train_label=np.array([r.get("train_label", "") for r in rows]),
        logits=logits, clf_emb=clf_emb.astype(np.float16), gen_emb=gen_emb.astype(np.float16),
    )
    write_json(out / "meta.json", {
        "dataset": args.dataset, "backend": args.backend, "holdout_seed": args.holdout_seed,
        "holdout": holdout, "known": known, "temperature": temperature, "teacher": TEACHER,
        "student": args.model if args.backend == "bert" else "tfidf+logreg",
        "general_embedding": GEN_MODEL if args.backend == "bert" else "tfidf+lsa",
        "pools": dict(Counter(r["pool"] for r in rows)),
        "novel_rows_per_intent": dict(Counter(r["gold"] for r in rows if r["pool"] == "novel")),
        "test_known_accuracy": acc, "train_minutes": round(minutes, 2),
    })
    print(f"wrote {out}")


if __name__ == "__main__":
    main()
