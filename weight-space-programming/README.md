# Weight-space programming: Qwen p50c reproduction

Reconstruct the authors' published weight patch and compare fresh local generations from the original and edited Qwen3.5-0.8B. This does **not** rerun the editor's discovery process.

## Sources and pinned inputs

- [Research post](https://rikiyat.github.io/blog/weight-space-programming/), November 2, 2026.
- [Authors' repository](https://github.com/RikiyaT/lm_understand-logs), commit `4d09ba6d6a7e891dd8063974dfe81b3d78e3494f`. Selected original files are preserved in `vendor/`; hashes are in `vendor/provenance.json`, licensing in `vendor/LICENSE`.
- Base: `Qwen/Qwen3.5-0.8B`, revision `2fc06364715b967f1860aea9cf38778875588b17`.
- Patch: `exp8_math/runs/p50c/edit/`. The two edited matrices are the MLP down projections in layers 15 and 19. The manifest counts 130,188 changed bfloat16 entries, versus 131,072 positions touched before rounding.
- Dataset: [HuggingFaceH4/MATH-500](https://huggingface.co/datasets/HuggingFaceH4/MATH-500), revision `6e4ed1a2a79af7d8630a6b768ec859cb5af4d3be`, `test.jsonl`; SHA-256 `35dc41080a3680858b27fa7e0533d2d547825316fc5dafe5d316f4ccc5a06132`.

## Local setup

WSL Ubuntu, RTX 4070 SUPER (12 GiB), existing `/home/misaki/venvs/vllm` environment. Observed versions: vLLM 0.31.0, PyTorch 2.13.0+cu132, Transformers 5.17.0, NumPy 2.3.5, safetensors 0.8.0. No existing environment packages were upgraded. Extra grading dependencies are isolated in this project's `.deps/`.

Run from this folder in WSL:

```bash
PY=/home/misaki/venvs/vllm/bin/python
uv pip install --python "$PY" --target .deps \
  math-verify==0.9.0 latex2sympy2_extended==1.11.0 antlr4-python3-runtime==4.13.2
"$PY" scripts/test_grade.py
"$PY" scripts/prepare.py \
  ~/.cache/huggingface/hub/models--Qwen--Qwen3.5-0.8B/snapshots/2fc06364715b967f1860aea9cf38778875588b17
```

Preparation reads the cached base without changing it, exports its text tensors using the authors' text-model configuration, applies the original patch, then reads both saved checkpoints back and verifies every tensor. It refuses to overwrite an existing checkpoint. `results/reconstruction.json` records the verification.

If the dataset is absent, download the pinned file:

```bash
mkdir -p data
curl -fL https://huggingface.co/datasets/HuggingFaceH4/MATH-500/resolve/6e4ed1a2a79af7d8630a6b768ec859cb5af4d3be/test.jsonl -o data/math500.jsonl
```

## Evaluation

The first comparison selects 16 of the 500 questions using Python `random.Random(20261103)`, before observing generations. Both variants get exactly the same questions. One sample per question is an exploratory check, **not** the published 500-question, four-sample evaluation.

```bash
"$PY" scripts/evaluate.py base --count 16 --samples 1
"$PY" scripts/evaluate.py p50c --count 16 --samples 1
```

Matching the authors: thinking enabled, their chat template and math instruction, bfloat16 weights, temperature 0.6, top-p 0.95, top-k 20, presence penalty 1.5, seed 0, and 32,768 maximum generated tokens. The final boxed answer is checked using math-verify 0.9.0. Extraction is adapted from their `mathqa.py`; its unrelated unpublished `mcqa` dependency is not needed here. We record hitting the token limit, which is **not by itself proof of a reasoning loop**.

Local resource settings: CUDA Graph capture sizes 1, 2, 4, 8, 16; at most 16 simultaneous sequences; GPU memory utilization 0.55. These and potentially different runtime/hardware versions can change sampled generations. Numeric equality to the original benchmark is not guaranteed even with bit-identical model tensors. An initial eager-mode attempt was stopped for poor throughput before any question completed; its protocol and log are retained as `results/attempt-eager-*` and are excluded from scoring. Both final arms use the same accelerated configuration and the original fixed question selection.

Each run saves `protocol.json`, complete `generations.jsonl`, and `summary.json`. Existing generations are never overwritten. Raw generated text, dependencies and model weights are git-ignored. Nothing has been committed or published.

This WSL runtime has no `nvcc`. A CUDA Graph startup attempt failed during FlashInfer's sampling warmup before generating answers; its log is retained as `results/attempt-flashinfer-eval.log`. The runner sets `VLLM_USE_FLASHINFER_SAMPLER=0` for both arms, using vLLM's standard sampler without changing the requested sampling distribution. This avoids installing a system CUDA toolkit.

For a full MATH-500 comparison (2,000 answers per model, potentially lengthy):

```bash
"$PY" scripts/evaluate.py base --count 500 --samples 4
"$PY" scripts/evaluate.py p50c --count 500 --samples 4
```

This patch reconstruction does not cover the other benchmarks or recreate the autonomous editor. A separately implemented, bounded independent discovery pilot is documented in [discovery/README.md](discovery/README.md); its resource limits and isolation differ from the authors' harness.

## Grader cross-check

`scripts/test_grade.py` checks extraction edge cases and equivalence, including parity with the published pure extraction functions. `scripts/check_reference_grading.py` downloads the authors' first-sample outputs from shard `math500_s0of10` for both models and checks our grading against their released scores. Its report, including downloaded-file hashes, is `results/reference-grading-check.json`. These are checks on published answers and are separate from new local inference.
