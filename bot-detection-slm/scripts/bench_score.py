"""Inference throughput of the scorer for a few batch settings, on the first N val prompts.

Usage: python scripts/bench_score.py --name q08b_60k --n 2000
"""
from __future__ import annotations

import argparse
import json
import sys
import time
from pathlib import Path

import torch
from peft import PeftModel

sys.path.insert(0, str(Path(__file__).resolve().parent.parent / "src"))
from common import OUTPUTS_DIR  # noqa: E402
from slm import Scorer, load_model, load_tokenizer, score  # noqa: E402
from train_lora import encoded_split  # noqa: E402


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--name", required=True)
    ap.add_argument("--n", type=int, default=2000)
    args = ap.parse_args()

    run_dir = OUTPUTS_DIR / "runs" / args.name
    model_id = json.loads((run_dir / "args.json").read_text())["model"]
    tok = load_tokenizer(model_id)
    model = PeftModel.from_pretrained(load_model(model_id), run_dir / "best_adapter").merge_and_unload()
    scorer = Scorer(model, tok.answer_ids).cuda().eval()
    _, encoded, _ = encoded_split(tok, model_id, "val", 768)
    encoded = encoded[:args.n]
    for batch, max_tokens in ((8, 4096), (16, 4096), (16, 8192), (32, 12000)):
        torch.cuda.empty_cache()
        torch.cuda.reset_peak_memory_stats()
        t0 = time.time()
        score(scorer, encoded, tok.pad_token_id, batch_size=batch, max_tokens=max_tokens)
        dt = time.time() - t0
        print(f"batch={batch} max_tokens={max_tokens}: {len(encoded) / dt:.1f} ex/s, "
              f"peak {torch.cuda.max_memory_allocated() / 2**30:.2f} GB, reserved {torch.cuda.max_memory_reserved() / 2**30:.2f} GB",
              flush=True)


if __name__ == "__main__":
    main()
