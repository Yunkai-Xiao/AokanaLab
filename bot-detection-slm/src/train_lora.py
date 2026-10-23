"""LoRA fine-tuning of Qwen3.5 as a human-vs-AI classifier on the sft split (both tasks, turn and conv).

Loss is binary cross-entropy on logit(ai) - logit(human) at the answer position, which is the
answer-token cross-entropy restricted to the two answer tokens. The best adapter is chosen by val
AUROC (README: val loss is a poor checkpoint signal), evaluated every --eval-every optimizer steps on
a val subset balanced per task; the signal is the mean of the turn and conv AUROCs.

Usage (WSL, venv active, from this folder):
  python src/train_lora.py --name q2b_full
  python src/train_lora.py --model Qwen/Qwen3.5-0.8B --train-n 60000 --name q08b_60k
"""
from __future__ import annotations

import argparse
import json
import math
import random
import time

import numpy as np
import torch
import torch.nn.functional as F
from peft import LoraConfig, get_peft_model
from sklearn.metrics import roc_auc_score

from common import DATA_DIR, OUTPUTS_DIR, ROOT, TASKS, load_meta, load_sft, write_json
from slm import Scorer, collate, encode, label_of, length_batches, load_model, load_tokenizer, lora_target_modules, score

CACHE_DIR = ROOT / "data" / "cache" / DATA_DIR.parent.name


def encoded_split(tok, model_id: str, split: str, max_len: int) -> tuple[list[str], list[list[int]], list[int]]:
    """(ids, token ids, labels) for a split, cached per tokenizer family and max_len."""
    family = model_id.split("/")[-1].split("-")[0]  # all Qwen3.5 sizes share one tokenizer
    path = CACHE_DIR / f"{family}_{split}_{max_len}.pt"
    if path.exists():
        return torch.load(path)
    rows = load_sft(split)
    data = ([r["id"] for r in rows], [encode(tok, r["messages"], max_len) for r in rows],
            [label_of(r["messages"]) for r in rows])
    path.parent.mkdir(parents=True, exist_ok=True)
    torch.save(data, path)
    return data


def balanced_subset(labels: list[int], n: int, seed: int) -> list[int]:
    rng = random.Random(seed)
    pos = [i for i, y in enumerate(labels) if y == 1]
    neg = [i for i, y in enumerate(labels) if y == 0]
    rng.shuffle(pos)
    rng.shuffle(neg)
    return sorted(pos[:n // 2] + neg[:n // 2])


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--model", default="Qwen/Qwen3.5-2B")
    ap.add_argument("--name", required=True)
    ap.add_argument("--train-n", type=int, default=0, help="balanced training subset size (0 = all)")
    ap.add_argument("--epochs", type=float, default=1.0)
    ap.add_argument("--max-len", type=int, default=1024, help="longest v2 prompt is ~800 tokens")
    ap.add_argument("--batch", type=int, default=8)
    ap.add_argument("--accum", type=int, default=2)
    ap.add_argument("--lr", type=float, default=5e-5)
    ap.add_argument("--warmup", type=float, default=0.05, help="fraction of optimizer steps")
    ap.add_argument("--r", type=int, default=16)
    ap.add_argument("--alpha", type=int, default=0, help="lora_alpha (default 2r)")
    ap.add_argument("--dropout", type=float, default=0.05)
    ap.add_argument("--eval-every", type=int, default=500)
    ap.add_argument("--val-n", type=int, default=3000)
    ap.add_argument("--max-steps", type=int, default=0, help="stop after this many optimizer steps (0 = no cap)")
    ap.add_argument("--no-grad-ckpt", action="store_true")
    ap.add_argument("--seed", type=int, default=42)
    args = ap.parse_args()
    args.alpha = args.alpha or 2 * args.r

    torch.manual_seed(args.seed)
    run_dir = OUTPUTS_DIR / "runs" / args.name
    run_dir.mkdir(parents=True, exist_ok=True)
    write_json(run_dir / "args.json", vars(args))

    tok = load_tokenizer(args.model)
    _, train_ids, train_y = encoded_split(tok, args.model, "train", args.max_len)
    val_row_ids, val_ids, val_y = encoded_split(tok, args.model, "val", args.max_len)
    val_meta = load_meta("val")
    assert [m["id"] for m in val_meta] == val_row_ids, "val: sft and meta rows are not aligned"
    if args.train_n:
        keep = balanced_subset(train_y, args.train_n, args.seed)
        train_ids, train_y = [train_ids[i] for i in keep], [train_y[i] for i in keep]
    # Balanced per task with val_n split evenly (val has only ~1.5k conv rows, so conv may get fewer).
    vkeep = []
    for t in TASKS:
        idx = [i for i, m in enumerate(val_meta) if m["task"] == t]
        vkeep += [idx[i] for i in balanced_subset([val_y[i] for i in idx], args.val_n // len(TASKS), args.seed)]
    val_ids, val_y = [val_ids[i] for i in vkeep], [val_y[i] for i in vkeep]
    val_task = [val_meta[i]["task"] for i in vkeep]
    print(f"val per task: { {t: val_task.count(t) for t in TASKS} }")
    print(f"train {len(train_ids):,}  val {len(val_ids):,}  "
          f"median len {int(np.median([len(x) for x in train_ids]))}  max {max(len(x) for x in train_ids)}")

    model = load_model(args.model)
    targets = lora_target_modules(model)
    model = get_peft_model(model, LoraConfig(r=args.r, lora_alpha=args.alpha, lora_dropout=args.dropout,
                                             target_modules=targets, bias="none"))
    model.print_trainable_parameters()
    if not args.no_grad_ckpt:
        model.gradient_checkpointing_enable(gradient_checkpointing_kwargs={"use_reentrant": False})
        model.enable_input_require_grads()
    scorer = Scorer(model, tok.answer_ids).cuda()
    scorer.train()

    params = [p for p in model.parameters() if p.requires_grad]
    opt = torch.optim.AdamW(params, lr=args.lr, weight_decay=0.0, betas=(0.9, 0.999))
    batches_per_epoch = math.ceil(len(train_ids) / args.batch)
    total_steps = int(batches_per_epoch * args.epochs) // args.accum
    if args.max_steps:
        total_steps = min(total_steps, args.max_steps)
    warmup = max(1, int(total_steps * args.warmup))
    sched = torch.optim.lr_scheduler.LambdaLR(
        opt, lambda s: min(1.0, (s + 1) / warmup) * 0.5 * (1 + math.cos(math.pi * min(1.0, s / total_steps))))
    print(f"{total_steps} optimizer steps, warmup {warmup}, effective batch {args.batch * args.accum}")

    log = open(run_dir / "train_log.jsonl", "a", encoding="utf-8")
    pad = tok.pad_token_id if tok.pad_token_id is not None else tok.eos_token_id
    lengths = [len(x) for x in train_ids]
    best, step, micro, t0 = -1.0, 0, 0, time.time()
    run_loss, run_n, epoch = 0.0, 0, 0

    def evaluate_val() -> tuple[float, dict[str, float], float]:
        """Mean of per-task AUROC (the checkpoint signal), per-task AUROC and val loss."""
        z = score(scorer, val_ids, pad)
        by_task = {}
        for t in TASKS:
            idx = [i for i, x in enumerate(val_task) if x == t]
            by_task[t] = float(roc_auc_score([val_y[i] for i in idx], [z[i] for i in idx]))
        return float(np.mean(list(by_task.values()))), by_task, float(F.binary_cross_entropy_with_logits(
            torch.tensor(z), torch.tensor(val_y, dtype=torch.float)))

    while step < total_steps:
        for b in length_batches(lengths, args.batch, shuffle=True, seed=args.seed + epoch):
            ids, mask = collate([train_ids[i] for i in b], pad, "cuda")
            y = torch.tensor([train_y[i] for i in b], dtype=torch.float, device="cuda")
            with torch.autocast("cuda", dtype=torch.bfloat16):
                logit = scorer(ids, mask)
            loss = F.binary_cross_entropy_with_logits(logit, y)
            (loss / args.accum).backward()
            run_loss += loss.item() * len(b)
            run_n += len(b)
            micro += 1
            if micro % args.accum:
                continue
            gnorm = torch.nn.utils.clip_grad_norm_(params, 1.0).item()
            opt.step()
            sched.step()
            opt.zero_grad(set_to_none=True)
            step += 1
            if step % 25 == 0:
                rate = run_n / (time.time() - t0)
                rec = {"step": step, "loss": run_loss / run_n, "gnorm": gnorm, "lr": sched.get_last_lr()[0],
                       "ex_per_s": rate, "mem_gb": torch.cuda.max_memory_allocated() / 2**30}
                print(json.dumps(rec), flush=True)
                log.write(json.dumps(rec) + "\n")
                log.flush()
                run_loss, run_n, t0 = 0.0, 0, time.time()
            if step % args.eval_every == 0 or step == total_steps:
                auroc, by_task, vloss = evaluate_val()
                rec = {"step": step, "val_auroc": auroc, "val_auroc_by_task": by_task, "val_loss": vloss}
                if auroc > best:
                    best = auroc
                    model.save_pretrained(run_dir / "best_adapter")
                    rec["saved"] = True
                print(json.dumps(rec), flush=True)
                log.write(json.dumps(rec) + "\n")
                log.flush()
                t0 = time.time()
            if step >= total_steps:
                break
        epoch += 1

    model.save_pretrained(run_dir / "last_adapter")
    write_json(run_dir / "train_summary.json", {"best_val_auroc": best, "steps": step})
    print(f"done: best val AUROC {best:.4f}")


if __name__ == "__main__":
    main()
