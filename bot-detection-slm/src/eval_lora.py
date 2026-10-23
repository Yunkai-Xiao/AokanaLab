"""Score every eval split with a trained LoRA adapter and report AUROC, recall at low FPR and per-tier/family AUROC.

Usage:
  python src/eval_lora.py --name q08b_60k                    # uses outputs/runs/<name>/best_adapter
  python src/eval_lora.py --name q08b_zeroshot --zero-shot   # base model, no adapter
"""
from __future__ import annotations

import argparse
import json
import math
import time

from peft import PeftModel

from common import EVAL_SPLITS, OUTPUTS_DIR, evaluate_split, format_row, load_meta, write_json, write_jsonl
from slm import Scorer, load_model, load_tokenizer, score
from train_lora import encoded_split


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--name", required=True)
    ap.add_argument("--adapter", default="best_adapter")
    ap.add_argument("--model", default="", help="base model (default: from the run's args.json)")
    ap.add_argument("--zero-shot", action="store_true")
    ap.add_argument("--max-len", type=int, default=1024)
    ap.add_argument("--splits", default=",".join(EVAL_SPLITS))
    args = ap.parse_args()

    run_dir = OUTPUTS_DIR / "runs" / args.name
    model_id = args.model
    if not model_id:
        model_id = json.loads((run_dir / "args.json").read_text())["model"]
    tok = load_tokenizer(model_id)
    model = load_model(model_id)
    if not args.zero_shot:
        model = PeftModel.from_pretrained(model, run_dir / args.adapter)
        model = model.merge_and_unload()
    scorer = Scorer(model, tok.answer_ids).cuda().eval()
    pad = tok.pad_token_id if tok.pad_token_id is not None else tok.eos_token_id

    results = {}
    for split in args.splits.split(","):
        t0 = time.time()
        ids, encoded, _ = encoded_split(tok, model_id, split, args.max_len)
        rows = load_meta(split)
        assert [r["id"] for r in rows] == ids, f"{split}: sft and meta rows are not aligned"
        logits = score(scorer, encoded, pad)
        results[split] = evaluate_split(rows, logits, threshold=0.0)
        write_jsonl(run_dir / "scores" / f"{split}.jsonl",
                    [{"id": r["id"], "label": r["label"], "logit": z, "score": 1 / (1 + math.exp(-z))}
                     for r, z in zip(rows, logits)])
        print(format_row(split, results[split]), f"({time.time() - t0:.0f}s)", flush=True)
        for t, m in results[split].get("by_task", {}).items():
            print(format_row(f"  task={t}", {"overall": m}), flush=True)

    write_json(run_dir / f"metrics_{args.adapter if not args.zero_shot else 'zeroshot'}.json",
               {"run": args.name, "model": model_id, "adapter": None if args.zero_shot else args.adapter,
                "results": results})


if __name__ == "__main__":
    main()
