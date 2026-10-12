"""Fine-tune ModernBERT, calibrate it with temperature scaling, and evaluate on the human-labeled test set.

Usage:
  python src/train_bert.py --dataset banking77 --labels human
  python src/train_bert.py --dataset banking77 --labels opus          # train/dev labels from the Opus labeler
  python src/train_bert.py --dataset abcd --labels human --train-split train_full

Writes outputs/runs/<dataset>/<run>/metrics.json and predictions.jsonl.
"""
from __future__ import annotations

import argparse
import shutil
import time

import numpy as np
import torch
import torch.nn.functional as F
from datasets import Dataset
from transformers import (AutoModelForSequenceClassification, AutoTokenizer, DataCollatorWithPadding, Trainer,
                          TrainingArguments)

from common import (DATASETS, OUTPUTS_DIR, ROOT, evaluate, load_labels, load_llm_labels, load_split,
                    load_training_rows, parent_fn, write_json, write_jsonl)

DEFAULT_MAX_LENGTH = {"banking77": 64, "abcd": 512}
DEFAULT_BATCH_SIZE = {"banking77": 32, "abcd": 8}


def fit_temperature(logits: np.ndarray, labels: np.ndarray) -> float:
    """Single temperature T minimizing NLL of softmax(logits / T) on held-out data."""
    logits_t = torch.tensor(logits, dtype=torch.float32)
    labels_t = torch.tensor(labels, dtype=torch.long)
    log_t = torch.zeros(1, requires_grad=True)
    opt = torch.optim.LBFGS([log_t], lr=0.1, max_iter=200)

    def closure():
        opt.zero_grad()
        loss = F.cross_entropy(logits_t / log_t.exp(), labels_t)
        loss.backward()
        return loss

    opt.step(closure)
    return log_t.detach().exp().item()


def softmax(logits: np.ndarray, temperature: float = 1.0) -> np.ndarray:
    return torch.softmax(torch.tensor(logits, dtype=torch.float32) / temperature, dim=-1).numpy()


def measure_latency_ms(model, tokenizer, texts: list[str], max_length: int) -> float:
    """Mean single-example latency (batch size 1), the way a live ticket would be classified."""
    device = model.device
    model.eval()
    with torch.no_grad(), torch.autocast(device.type, dtype=torch.bfloat16, enabled=device.type == "cuda"):
        for t in texts[:10]:  # warm-up
            model(**tokenizer(t, return_tensors="pt", truncation=True, max_length=max_length).to(device))
        if device.type == "cuda":
            torch.cuda.synchronize()
        start = time.perf_counter()
        for t in texts:
            model(**tokenizer(t, return_tensors="pt", truncation=True, max_length=max_length).to(device))
        if device.type == "cuda":
            torch.cuda.synchronize()
    return (time.perf_counter() - start) / len(texts) * 1000


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--dataset", choices=DATASETS, required=True)
    ap.add_argument("--labels", default="human", help='"human" or an LLM labeler run name, e.g. "opus"')
    ap.add_argument("--train-split", default="train", choices=("train", "train_full"))
    ap.add_argument("--model", default="answerdotai/ModernBERT-base")
    ap.add_argument("--epochs", type=int, default=5)
    ap.add_argument("--lr", type=float, default=5e-5)
    ap.add_argument("--batch-size", type=int, default=None,
                    help="per-step batch; defaults keep long ABCD dialogues within 12 GB of VRAM")
    ap.add_argument("--effective-batch-size", type=int, default=32, help="reached with gradient accumulation")
    ap.add_argument("--max-length", type=int, default=None)
    ap.add_argument("--seed", type=int, default=42)
    ap.add_argument("--agree-with", default=None,
                    help="LLM run name; keep only training rows where it gives the same label (noise filter)")
    ap.add_argument("--calib", default="train", choices=("train", "human"),
                    help='temperature-fit set: "train" = dev with the training label source; '
                         '"human" = a small human-checked set (first --calib-size dev rows, human labels)')
    ap.add_argument("--calib-size", type=int, default=300)
    ap.add_argument("--save-model", action="store_true", help="Keep the fine-tuned model under models/")
    args = ap.parse_args()

    max_length = args.max_length or DEFAULT_MAX_LENGTH[args.dataset]
    batch_size = args.batch_size or DEFAULT_BATCH_SIZE[args.dataset]
    grad_accum = max(1, args.effective_batch_size // batch_size)
    model_tag = args.model.split("/")[-1]
    label_tag = args.labels + (f"+agree-{args.agree_with}" if args.agree_with else "")
    calib_tag = "" if args.calib == "train" else f"__calib-human{args.calib_size}"
    run = f"{model_tag}__{label_tag}__{args.train_split}{calib_tag}__seed{args.seed}"
    run_dir = OUTPUTS_DIR / "runs" / args.dataset / run
    ckpt_dir = ROOT / "models" / "checkpoints" / args.dataset / run

    label_names = list(load_labels(args.dataset))
    label2id = {name: i for i, name in enumerate(label_names)}
    train_rows = load_training_rows(args.dataset, args.train_split, args.labels)
    n_before_filter = len(train_rows)
    if args.agree_with:
        other = load_llm_labels(args.dataset, args.agree_with)
        train_rows = [r for r in train_rows if other.get(r["id"]) == r["label"]]
        print(f"agreement filter: kept {len(train_rows)}/{n_before_filter} rows where {args.agree_with} agrees")
    dev_rows = load_training_rows(args.dataset, "dev", args.labels)  # same label source as training, as in production
    test_rows = load_split(args.dataset, "test")                      # always human labels = ground truth
    test_llm_ids = {r["id"] for r in load_split(args.dataset, "test_llm")}

    tokenizer = AutoTokenizer.from_pretrained(args.model)
    model = AutoModelForSequenceClassification.from_pretrained(
        args.model, num_labels=len(label_names), id2label=dict(enumerate(label_names)), label2id=label2id,
    )

    def to_dataset(rows: list[dict]) -> Dataset:
        ds = Dataset.from_dict({"text": [r["text"] for r in rows], "label": [label2id[r["label"]] for r in rows]})
        return ds.map(lambda b: tokenizer(b["text"], truncation=True, max_length=max_length), batched=True,
                      remove_columns=["text"])

    train_ds, dev_ds, test_ds = to_dataset(train_rows), to_dataset(dev_rows), to_dataset(test_rows)

    training_args = TrainingArguments(
        output_dir=str(ckpt_dir),
        num_train_epochs=args.epochs,
        learning_rate=args.lr,
        per_device_train_batch_size=batch_size,
        gradient_accumulation_steps=grad_accum,
        per_device_eval_batch_size=batch_size * 2,
        warmup_steps=0.1,  # a float in [0, 1) is a ratio of total steps
        weight_decay=0.01,
        eval_strategy="epoch",
        save_strategy="epoch",
        save_total_limit=1,
        load_best_model_at_end=True,
        metric_for_best_model="accuracy",
        bf16=torch.cuda.is_available(),
        logging_steps=50,
        report_to="none",
        dataloader_num_workers=0,
        seed=args.seed,
    )
    trainer = Trainer(
        model=model,
        args=training_args,
        train_dataset=train_ds,
        eval_dataset=dev_ds,
        processing_class=tokenizer,
        data_collator=DataCollatorWithPadding(tokenizer),
        compute_metrics=lambda p: {"accuracy": float((p.predictions.argmax(-1) == p.label_ids).mean())},
    )
    start = time.perf_counter()
    trainer.train()
    train_minutes = (time.perf_counter() - start) / 60

    # Fit the temperature two ways so every run reports both: on dev with the training label source (all you have
    # without human review), and on a small human-checked set (the reviewed "semi-gold" sample).
    human_calib_ds = to_dataset(load_split(args.dataset, "dev")[: args.calib_size])
    temps = {
        "train": fit_temperature(trainer.predict(dev_ds).predictions, np.array(dev_ds["label"])),
        "human": fit_temperature(trainer.predict(human_calib_ds).predictions, np.array(human_calib_ds["label"])),
    }
    temperature = temps[args.calib]
    test_logits = trainer.predict(test_ds).predictions

    gold = [r["label"] for r in test_rows]
    parent = parent_fn(args.dataset)
    results = {}
    for name, temp in (("uncalibrated", 1.0), ("calibrated_train", temps["train"]),
                       ("calibrated_human", temps["human"]), ("calibrated", temperature)):
        probs = softmax(test_logits, temp)
        pred = [label_names[i] for i in probs.argmax(1)]
        conf = probs.max(1).tolist()
        sub = [i for i, r in enumerate(test_rows) if r["id"] in test_llm_ids]
        results[name] = {
            "test": evaluate(gold, pred, conf, parent_of=parent),
            "test_llm": evaluate([gold[i] for i in sub], [pred[i] for i in sub], [conf[i] for i in sub], parent_of=parent),
        }
        if name == "calibrated":
            write_jsonl(run_dir / "predictions.jsonl",
                        [{"id": r["id"], "gold": g, "pred": p, "confidence": round(c, 4)}
                         for r, g, p, c in zip(test_rows, gold, pred, conf)])

    latency = measure_latency_ms(trainer.model, tokenizer, [r["text"] for r in test_rows[:300]], max_length)
    metrics = {
        "run": run, "dataset": args.dataset, "labels": args.labels, "train_split": args.train_split,
        "model": args.model, "n_train": len(train_rows), "n_train_before_filter": n_before_filter,
        "agree_with": args.agree_with, "calib": args.calib if args.calib == "train" else f"human{args.calib_size}",
        "n_dev": len(dev_rows), "max_length": max_length,
        "temperature": temperature, "temperatures": temps, "train_minutes": round(train_minutes, 2), "latency_ms_batch1": round(latency, 2),
        "gpu": torch.cuda.get_device_name(0) if torch.cuda.is_available() else "cpu",
        **results,
    }
    write_json(run_dir / "metrics.json", metrics)

    if args.save_model:
        trainer.save_model(str(ROOT / "models" / args.dataset / run))
    shutil.rmtree(ckpt_dir, ignore_errors=True)

    c = results["calibrated"]["test"]
    u = results["uncalibrated"]["test"]
    print(f"\n{run}: acc={c['accuracy']:.4f} macroF1={c['macro_f1']:.4f} ECE uncal={u['ece']:.4f} "
          f"train-labels={results['calibrated_train']['test']['ece']:.4f} "
          f"human{args.calib_size}={results['calibrated_human']['test']['ece']:.4f} "
          f"latency={latency:.1f}ms train={train_minutes:.1f}min")


if __name__ == "__main__":
    main()
