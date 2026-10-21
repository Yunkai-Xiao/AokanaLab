"""Training throughput and peak memory of the LoRA scorer on random prompts (no dataset needed).

Usage: python scripts/bench_lora.py --model Qwen/Qwen3.5-0.8B --batch 8 --seq 256
"""
from __future__ import annotations

import argparse
import sys
import time
from pathlib import Path

import torch
import torch.nn.functional as F
from peft import LoraConfig, get_peft_model

sys.path.insert(0, str(Path(__file__).resolve().parent.parent / "src"))
from slm import Scorer, load_model, load_tokenizer, lora_target_modules  # noqa: E402


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--model", default="Qwen/Qwen3.5-0.8B")
    ap.add_argument("--batch", type=int, default=8)
    ap.add_argument("--seq", type=int, default=256)
    ap.add_argument("--steps", type=int, default=12)
    ap.add_argument("--no-grad-ckpt", action="store_true")
    args = ap.parse_args()

    tok = load_tokenizer(args.model)
    base = load_model(args.model)
    model = get_peft_model(base, LoraConfig(r=16, lora_alpha=32, target_modules=lora_target_modules(base), bias="none"))
    if not args.no_grad_ckpt:
        model.gradient_checkpointing_enable(gradient_checkpointing_kwargs={"use_reentrant": False})
        model.enable_input_require_grads()
    scorer = Scorer(model, tok.answer_ids).cuda().train()
    opt = torch.optim.AdamW([p for p in model.parameters() if p.requires_grad], lr=1e-5)

    ids = torch.randint(1000, 50000, (args.batch, args.seq), device="cuda")
    mask = torch.ones_like(ids)
    y = torch.randint(0, 2, (args.batch,), device="cuda").float()
    for i in range(args.steps):
        if i == 2:
            torch.cuda.synchronize()
            t0 = time.time()
        with torch.autocast("cuda", dtype=torch.bfloat16):
            loss = F.binary_cross_entropy_with_logits(scorer(ids, mask), y)
        loss.backward()
        opt.step()
        opt.zero_grad(set_to_none=True)
    torch.cuda.synchronize()
    dt = (time.time() - t0) / (args.steps - 2)
    print(f"{args.model} batch={args.batch} seq={args.seq} ckpt={not args.no_grad_ckpt}: "
          f"{dt * 1000:.0f} ms/step, {args.batch / dt:.1f} ex/s, peak {torch.cuda.max_memory_allocated() / 2**30:.2f} GB")


if __name__ == "__main__":
    main()
