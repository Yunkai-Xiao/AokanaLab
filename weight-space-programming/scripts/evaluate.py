"""Paired MATH-500 evaluation; each variant runs in its own process."""
import argparse
import hashlib
import importlib.metadata
import json
import os
import random
import re
import time
from pathlib import Path

from grade import correct, extract

ROOT = Path(__file__).resolve().parents[1]
# This WSL runtime has CUDA libraries but no nvcc. Avoid FlashInfer's
# sampling warmup JIT; keep the standard vLLM sampler for both arms.
os.environ["VLLM_USE_FLASHINFER_SAMPLER"] = "0"


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("variant", choices=["base", "p50c"])
    ap.add_argument("--count", type=int, default=16)
    ap.add_argument("--samples", type=int, default=1)
    ap.add_argument("--max-tokens", type=int, default=32768)
    ap.add_argument("--gpu-memory", type=float, default=0.55)
    ap.add_argument("--checkpoint", type=Path)
    ap.add_argument("--label")
    args = ap.parse_args()
    if args.checkpoint is not None and not args.label:
        ap.error("A custom checkpoint requires a separate output --label")
    if args.label and not re.fullmatch(r"[A-Za-z0-9_-]+", args.label):
        ap.error("Invalid output label")
    label = args.label or args.variant
    if not 1 <= args.count <= 500 or args.samples < 1:
        ap.error("count must be 1..500 and samples >= 1")
    dataset = ROOT / "data/math500.jsonl"
    rows = [json.loads(line) for line in dataset.read_text().splitlines()]
    assert len(rows) == 500
    indices = sorted(random.Random(20261103).sample(range(500), args.count))
    rows = [rows[i] for i in indices]
    out = ROOT / f"results/{label}-n{args.count}-s{args.samples}-t{args.max_tokens}"
    out.mkdir(parents=True, exist_ok=True)
    if (out / "generations.jsonl").exists():
        raise FileExistsError(f"Refusing to overwrite {out}")
    sampling = dict(n=args.samples, temperature=0.6, top_p=0.95, top_k=20,
                    presence_penalty=1.5, max_tokens=args.max_tokens, seed=0)
    metadata = {"variant": label, "indices": indices, "ids": [r["unique_id"] for r in rows],
                "dataset_sha256": hashlib.sha256(dataset.read_bytes()).hexdigest(),
                "sampling": sampling, "thinking": True, "gpu_memory_utilization": args.gpu_memory,
                "max_num_seqs": 16, "enforce_eager": False,
                "compilation_config": {"cudagraph_capture_sizes": [1, 2, 4, 8, 16]},
                "VLLM_USE_FLASHINFER_SAMPLER": "0",
                "versions": {p: importlib.metadata.version(p) for p in ("vllm", "torch", "transformers")},
                "scope": "full MATH-500 avg@4" if args.count == 500 and args.samples == 4 and args.max_tokens == 32768 else "exploratory subset; not full paper replication"}
    (out / "protocol.json").write_text(json.dumps(metadata, indent=2) + "\n")
    from transformers import AutoTokenizer
    from vllm import LLM, SamplingParams
    ckpt = str(args.checkpoint.resolve() if args.checkpoint else ROOT / "models" / args.variant)
    tok = AutoTokenizer.from_pretrained(ckpt, local_files_only=True)
    instruction = "Please reason step by step, and put your final answer within \\boxed{}."
    prompts = [tok.apply_chat_template([{"role": "user", "content": r["problem"] + "\n" + instruction}],
               tokenize=False, add_generation_prompt=True, enable_thinking=True) for r in rows]
    llm = LLM(model=ckpt, dtype="bfloat16", gpu_memory_utilization=args.gpu_memory,
              max_model_len=args.max_tokens + 2048, max_num_seqs=16,
              compilation_config={"cudagraph_capture_sizes": [1, 2, 4, 8, 16]},
              disable_log_stats=False, seed=0)
    t0 = time.monotonic()
    outputs = llm.generate(prompts, SamplingParams(**sampling))
    records = []
    with (out / "generations.jsonl").open("w") as f:
        for row, output in zip(rows, outputs, strict=True):
            for sample in output.outputs:
                if sample.finish_reason not in ("stop", "length"):
                    raise RuntimeError(f"Incomplete generation: {sample.finish_reason}")
                pred = extract(sample.text)
                record = dict(id=row["unique_id"], sample=sample.index, gold=row["answer"], pred=pred,
                              correct=correct(pred, row["answer"]), tokens=len(sample.token_ids),
                              finish_reason=sample.finish_reason, text=sample.text)
                f.write(json.dumps(record) + "\n")
                records.append(record)
    assert len(records) == args.count * args.samples
    summary = {"variant": label, "problems": args.count, "samples": len(records),
               "correct": sum(r["correct"] for r in records),
               "accuracy": sum(r["correct"] for r in records) / len(records),
               "token_limit_count": sum(r["finish_reason"] == "length" for r in records),
               "token_limit_share": sum(r["finish_reason"] == "length" for r in records) / len(records),
               "mean_tokens": sum(r["tokens"] for r in records) / len(records),
               "seconds_generation_and_grading": time.monotonic() - t0, "scope": metadata["scope"]}
    (out / "summary.json").write_text(json.dumps(summary, indent=2) + "\n")
    print(json.dumps(summary, indent=2), flush=True)


if __name__ == "__main__":
    main()
