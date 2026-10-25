# Bot detection SLM: is this customer a person or an AI?

Can a small local model tell whether a customer in a customer-service chat is a human or an AI (an LLM, or an AI
agent acting as the customer)? This project fine-tunes Qwen3.5 with LoRA on one RTX 4070 SUPER and compares it with
a character n-gram baseline on the private botdet dataset.

The code in `src/` targets **botdet v2** (below). The v1 results further down are kept as they were; the code that
produced them is at commit `03dc681`.

## v2: two tasks, Qwen3.5-2B

botdet v2 adds round-2 dialogue-level data to the v1 data and asks two questions with one model; the system prompt
says which:

- **turn**: is this one customer message AI-written? (the v1 task, plus round-2 dialogues where an AI rewrote or
  took over the customer)
- **conv**: is this customer an AI at any point? The model sees the first 8 customer messages only, with no agent
  text.

Train has 306,948 rows (283,804 turn, 23,144 conv). Test splits: the four round-1 turn splits, then `*_dlgturn`
(turn task on round-2 dialogues) and `*_conv`, each in-distribution (`id`), with unseen generator families
(`heldout_model`) and with an unseen human source (`heldout_source`). All but `test_external` are 50/50 and
length-balanced. Construction details: `data/botdet-v2/README.md`.

**Model**: Qwen3.5-2B + LoRA (r 16, alpha 32, all language-model linear layers), lr 5e-5, effective batch 16, one
epoch (19,184 steps, 7.0 h at ~12.5 ex/s), max length 1,024 tokens (no v2 prompt is truncated). Checkpoint chosen by
the mean of turn and conv val AUROC (balanced 1,500 turn + 1,454 conv val rows, every 500 steps); best at step
18,500 (turn 0.977, conv 0.987). **Baseline**: char 1-4-gram TF-IDF + logistic regression, one model per task, the
turn model reading only the target message and the conv model only the customer messages.

| split | task | TF-IDF AUROC | 2B AUROC | TF-IDF R@1%FPR | 2B R@1%FPR | TF-IDF R@0.1%FPR | 2B R@0.1%FPR |
|---|---|---|---|---|---|---|---|
| test_id | turn | 0.938 | **0.981** | 0.473 | **0.746** | 0.261 | **0.564** |
| test_heldout_model | turn | 0.928 | **0.971** | 0.466 | **0.709** | 0.323 | **0.510** |
| test_heldout_source | turn | 0.836 | **0.927** | 0.213 | **0.414** | 0.075 | **0.206** |
| test_external | turn | 0.681 | **0.790** | 0.042 | **0.259** | 0.004 | **0.011** |
| test_id_dlgturn | turn | 0.825 | **0.956** | 0.253 | **0.701** | 0.123 | **0.559** |
| test_heldout_model_dlgturn | turn | 0.850 | **0.963** | 0.293 | **0.772** | 0.072 | **0.672** |
| test_heldout_source_dlgturn | turn | 0.737 | **0.932** | 0.113 | **0.580** | 0.023 | **0.359** |
| test_id_conv | conv | 0.962 | **0.988** | 0.703 | **0.882** | 0.475 | **0.774** |
| test_heldout_model_conv | conv | 0.971 | **0.987** | 0.791 | **0.918** | 0.636 | **0.810** |
| test_heldout_source_conv | conv | 0.919 | **0.961** | 0.535 | **0.753** | 0.263 | **0.482** |

- **The 2B model beats TF-IDF on every split and every metric.** The gap is largest on the new round-2 turn
  splits, where a rewritten or taken-over customer leaves few surface n-grams: on held-out source, AUROC 0.737 ->
  0.932 and recall at 1% FPR 11% -> 58%.
- **conv is easy for both** (eight messages from one AI writer share a style), so the useful conv numbers are
  low-FPR recall and held-out source: 48% of AI customers caught at 0.1% FPR there, vs 26% for TF-IDF.
- **Takeover is the hardest mode.** In `test_heldout_source_conv`, AUROC per mode is 0.986 for `rewrite_customer`,
  0.994 for `full_ai` and 0.870 for `takeover`, where the first few messages are real.
- **External data is still weak at strict thresholds.** AUROC 0.790 (TF-IDF 0.681), but at 0.1% FPR only 1.1% of
  AI messages are caught; SPADE-GPT is the weakest source (0.682).
- **Seeing context hurts TF-IDF on round-1 data and helps on round-2.** The whole-prompt TF-IDF variant
  (`tfidf_char14__full`) drops on round-1 turn splits (test_id 0.869) and rises on `*_dlgturn` (held-out source
  0.790), where the AI customer's earlier turns are in the context.

- **Report** (examples per mode, bootstrap intervals, ROC curves at low FPR, label noise in conv takeover, training
  curves): [`report/v2/index.html`](report/v2/index.html), built by `scripts/build_report_v2.py`
- **All numbers**, plus AUROC per mode, tier and generator family: [`outputs/v2/report.md`](outputs/v2/report.md) and
  [`outputs/v2/report_data.json`](outputs/v2/report_data.json)

### v2 data and pipeline

Download `botdet-v2.tar.gz` from the team Drive folder into `data/raw/`, then:

```bash
tar -xzf data/raw/botdet-v2.tar.gz -C data     # -> data/botdet-v2/{dataset_v2,scripts,README.md,...}
```

Commands run from this folder in WSL with the venv active (setup below). Outputs go to `outputs/v2/`.

```bash
python src/baseline_tfidf.py                   # TF-IDF per task (CPU, ~2 min)
python src/baseline_tfidf.py --input full      # turn model reads the whole prompt (~7 min)
python src/train_lora.py --name q2b_full       # Qwen3.5-2B, all 306,948 rows, ~7 h
bash scripts/eval_runs.sh q2b_full             # every split, ~35 min
python src/report.py                           # -> outputs/v2/report.md
```

The adapter is released as [`model/qwen35-2b-botdet-v2-lora/`](model/qwen35-2b-botdet-v2-lora/), with a model card
that shows how to score both tasks. `src/predict.py` builds turn-task prompts only:

```bash
python src/predict.py --adapter model/qwen35-2b-botdet-v2-lora --max-len 1024 --input my_chats.jsonl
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

## Notes

- **Objective.** The model reads the dataset's prompt rendered with the chat template and
  `add_generation_prompt=True`; the score is softmax over the next-token logits of `ai` and `human`. Training
  minimises cross-entropy on exactly that two-way choice, using only the last prompt token's hidden state, so the
  full-vocabulary logits are never computed.
- **Checkpoints are chosen by val AUROC**, not val loss: in v2 the mean of turn and conv AUROC on a val subset
  balanced per task, every 500 steps.
- **Rank and threshold on the logit, not on P(ai).** The full model is confident enough that float32 sigmoid returns
  exactly 1.0 for thousands of messages; ranking by P(ai) ties them and hid the 0.1%-FPR region (in v1, recall read
  as 0% on held-out source instead of 18.6%). Scores files store both `logit` and `score`.
- **Keep inference batches small on a 12 GB card under Windows.** At batch 32 the allocator reserved all VRAM,
  WDDM spilled into shared memory and scoring fell from ~110 to ~14 examples/s (`scripts/bench_score.py`).
- **The data is a proxy.** The human side is crowd workers on scripted tasks (2017–2021). Re-validate on real
  transcripts and set the threshold there before relying on the model.

## Layout

```
src/common.py            paths, data loading, AUROC / recall-at-FPR / per-task, mode, tier and family metrics
src/slm.py               prompt encoding, model loading, LoRA targets, the two-token scorer, batched scoring
src/baseline_tfidf.py    TF-IDF + logistic regression baseline, one model per task
src/train_lora.py        LoRA training with periodic per-task val AUROC
src/eval_lora.py         score every split with an adapter (or zero-shot)
src/predict.py           score new conversations (turn task)
src/report.py            outputs/v2/report.md
scripts/                 benchmarks and the v1 report builder
outputs/v2/runs/<run>/   v2 args, training log, metrics (per-example scores and adapters are git-ignored)
outputs/v2/report.md     v2 results
report/v2/               v2 report page; build_report_v2.py fills template.html into index.html
model/qwen35-2b-botdet-v2-lora/   released v2 adapter + model card
outputs/runs/, outputs/report*, report/index.html, model/qwen35-0.8b-botdet-lora/   v1 results, report and adapter
```

## v1 (archived)

Results on botdet v1 (turn task only), Qwen3.5-0.8B. The commands in this section need the code at commit
`03dc681`.

- **Report** (findings, ROC curves, per-tier and per-family breakdowns): [`report/index.html`](report/index.html)
- **Model**: [`model/qwen35-0.8b-botdet-lora/`](model/qwen35-0.8b-botdet-lora/) (LoRA adapter + model card)
- **All numbers**: [`outputs/report.md`](outputs/report.md) and [`outputs/report_data.json`](outputs/report_data.json)
- **Published results for context** (RAID, UChicago Booth audit, SPADE, Turing test): [`research/industry_comparison.md`](research/industry_comparison.md)

### v1 results (AUROC, full splits)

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

### v1 data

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

### v1 pipeline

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
