# Bot detection SLM: is this customer a person or an AI?

Can a small local model tell whether a customer-service message was written by a human or by an AI (an LLM, or an
AI agent acting as the customer)? This project fine-tunes Qwen3.5-0.8B with LoRA on one RTX 4070 SUPER, first on a
60k subset and then on all 254k training examples, and compares it with a character n-gram baseline on the private
botdet dataset.

- **Report** (findings, ROC curves, per-tier and per-family breakdowns): [`report/index.html`](report/index.html)
- **Model**: [`model/qwen35-0.8b-botdet-lora/`](model/qwen35-0.8b-botdet-lora/) (LoRA adapter + model card)
- **All numbers**: [`outputs/report.md`](outputs/report.md) and [`outputs/report_data.json`](outputs/report_data.json)
- **Published results for context** (RAID, UChicago Booth audit, SPADE, Turing test): [`research/industry_comparison.md`](research/industry_comparison.md)

## Results (AUROC, full splits)

| Model | val | test_id | held-out model | held-out source | external |
|---|---|---|---|---|---|
| TF-IDF char 1–4-gram + LR, target message only | 0.936 | 0.939 | 0.926 | 0.838 | 0.655 |
| Qwen3.5-0.8B + LoRA, 60k examples (~1 h) | 0.964 | 0.965 | 0.954 | 0.910 | 0.670 |
| **Qwen3.5-0.8B + LoRA, all 254k examples (3 h 39 min)** | **0.979** | **0.979** | **0.969** | **0.927** | **0.719** |
| Ensemble of the full SLM and TF-IDF (fitted on val) | 0.980 | 0.980 | 0.971 | 0.928 | 0.721 |

Held-out source (a human dataset never seen in training) and external (other authors' synthetic customers) are the
real tests. At 1% FPR the full model catches 43.0% of AI messages on held-out source (baseline 21.4%); at 0.1% FPR,
18.6% (baseline 7.5%). The ensemble adds too little to justify a second model. The released adapter is the
full-data run.

**Does a bigger base model help?** Qwen3.5-2B on the same 60k subset and settings (run `q2b_60k`, ~1.3 h, half the
inference speed) scores 0.969 / 0.957 / 0.921 / 0.704 on test_id / held-out model / held-out source / external: better
than 0.8B on 60k everywhere, most on external (+0.035), but still below 0.8B on all 254k. A full-data 2B run (~5.5 h)
has not been done.

## Data

Each example is a real customer-service conversation up to one customer turn, and the question is whether a human or an
AI wrote that turn. Human turns come from five crowd-sourced typed dialogue datasets collected before 2022 (ABCD,
MultiDoGO, MultiWOZ 2.2, Taskmaster-1 self-dialogs, Taskmaster-3). AI turns were generated in continuation mode: one of
31 Bedrock models from 14 families saw the real conversation up to that turn and wrote it, under one of four prompt
tiers (`naive`, `persona`, `adversarial` = told to pass as human, `agent_on_behalf`). The real turn is the paired
human example, so both classes share context, domain and position. Splits are by conversation; Gemma, Nemotron and
Palmyra are held out as unseen generators, Taskmaster-1 as an unseen human source, and every split is length-balanced.
`test_external` uses SPADE and Frames-synthetic from another group. The report's
[Task and data](report/index.html#task) section has the full construction.

The dataset is private and is never committed (`data/` is git-ignored). Download `botdet-dataset.tar.gz` from the
team Drive folder into `data/raw/`, then:

```bash
tar -xzf data/raw/botdet-dataset.tar.gz -C data     # -> data/botdet/{dataset,scripts,mac_run,...}
```

## Setup

Linux or WSL2 with an NVIDIA GPU. Qwen3.5's linear-attention layers need `flash-linear-attention`; on native
Windows it does not build, so everything here runs in WSL2 Ubuntu. `causal-conv1d` is optional (it needs nvcc;
without it transformers uses a PyTorch fallback for the short convolution).

```bash
uv venv ~/venvs/botdet --python 3.12 && source ~/venvs/botdet/bin/activate
uv pip install torch --torch-backend=auto
uv pip install -r requirements.txt
```

## Pipeline

Commands run from this folder.

```bash
python src/baseline_tfidf.py                        # TF-IDF baseline on the target message (CPU, ~5 min)
python src/baseline_tfidf.py --input full           # same on the whole prompt
python scripts/bench_lora.py --model Qwen/Qwen3.5-0.8B --batch 8   # throughput / memory check
python src/train_lora.py --model Qwen/Qwen3.5-0.8B --train-n 60000 --name q08b_60k   # ~1 h
python src/train_lora.py --model Qwen/Qwen3.5-0.8B --name q08b_full --eval-every 500  # ~3.7 h, released model
bash scripts/eval_runs.sh q08b_60k q08b_full        # every split -> outputs/runs/<run>/
python src/eval_lora.py --name q08b_zeroshot --model Qwen/Qwen3.5-0.8B --zero-shot
python src/report.py                                # -> outputs/report.md
python scripts/build_report_data.py                 # -> outputs/report_data.json + report/index.html
```

Score new conversations with the released adapter:

```bash
python src/predict.py --input my_chats.jsonl --output my_scores.jsonl
```

## Notes

- **Objective.** The model reads the dataset's prompt rendered with the chat template and
  `add_generation_prompt=True`; the score is softmax over the next-token logits of `ai` and `human`. Training
  minimises cross-entropy on exactly that two-way choice, using only the last prompt token's hidden state, so the
  full-vocabulary logits are never computed.
- **Checkpoints are chosen by val AUROC**, evaluated every 250 or 500 steps on 3,000 balanced val examples.
- **Rank and threshold on the logit, not on P(ai).** The full model is confident enough that float32 sigmoid returns
  exactly 1.0 for thousands of messages; ranking by P(ai) ties them and hid the 0.1%-FPR region (recall read as 0%
  on held-out source instead of 18.6%). Scores files store both `logit` and `score`.
- **Keep inference batches small on a 12 GB card under Windows.** At batch 32 the allocator reserved all VRAM,
  WDDM spilled into shared memory and scoring fell from ~110 to ~14 examples/s (`scripts/bench_score.py`).
- **The data is a proxy.** The human side is crowd workers on scripted tasks (2017–2021). Re-validate on real
  transcripts and set the threshold there before relying on the model.

## Layout

```
src/common.py            paths, data loading, AUROC / recall-at-FPR / per-tier and per-family metrics
src/slm.py               prompt encoding, model loading, LoRA targets, the two-token scorer, batched scoring
src/baseline_tfidf.py    TF-IDF + logistic regression baseline
src/train_lora.py        LoRA training with periodic val AUROC
src/eval_lora.py         score every split with an adapter (or zero-shot)
src/predict.py           score new conversations
src/report.py            outputs/report.md
scripts/                 benchmarks and the report builder
report/template.html     report page; build_report_data.py fills it into report/index.html
model/                   released LoRA adapter
outputs/runs/<run>/      args, training log, metrics (per-example scores are git-ignored)
```
