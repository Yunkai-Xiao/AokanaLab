# Ticket classifier: distilling Claude Opus into a small intent model

Can a small local model predict why a customer contacted support, if Claude Opus 5.5 labels the training data
instead of people? This project tests that on two public customer-support datasets with human answer keys,
and recommends a production design: a ModernBERT student handles ~80% of tickets, Opus answers the rest,
and ~300 human-reviewed tickets per round calibrate and evaluate the model.

- **Report** (narrative, charts, recommendation): [`report/index.html`](report/index.html)
- **Follow-up: new-issue detection** (do new complaint types surface on their own?): [`NOVELTY.md`](NOVELTY.md)
- **All numbers**: [`outputs/report.md`](outputs/report.md) and [`outputs/report_data.json`](outputs/report_data.json)

| Dataset | Content | Intents |
|---|---|---|
| BANKING77 | Single-sentence banking support questions (PolyAI, CC BY 4.0) | 77 |
| ABCD | Multi-turn e-commerce support chats (ASAPP, MIT) | 52 (10 top-level flows) |

## Setup

Python 3.12 and an NVIDIA GPU (tested on an RTX 4070 SUPER, 12 GB).

```bash
python -m venv .venv
.venv/Scripts/python -m pip install torch==2.12.0 --index-url https://download.pytorch.org/whl/cu130
.venv/Scripts/python -m pip install -r requirements.txt
bash scripts/download_data.sh
```

Bedrock credentials go in `.env` (copy `.env.example`; it is git-ignored). A short-term Bedrock API key in
`AWS_BEARER_TOKEN_BEDROCK` works, as do normal AWS credentials. The project `.env` overrides variables inherited
from the shell or from Claude Code settings.

## Pipeline

Commands run from this folder; `py` means `.venv/Scripts/python`.

```bash
py src/prepare_data.py            # splits: train (3,000), train_full, dev (500), test, test_llm (~1,000)
py src/build_guidelines.py        # category guide + 2 examples per label for the v2 prompt

# Teacher labels. Dry-run first to see the estimated cost, then a small pilot, then the full run.
py src/llm_label.py --dataset abcd --model opus --prompt v2 --effort medium --splits test_llm --dry-run
py src/llm_label.py --dataset abcd --model opus --prompt v2 --effort medium --splits train_full,dev,test_llm --max-usd 60
py src/llm_label.py --dataset abcd --model sonnet --prompt v2 --effort medium --splits train_full,dev   # for review selection

# Baselines and students (one GPU job at a time; 3 seeds each)
py src/baseline_tfidf.py --dataset abcd --labels opus-v2-medium --train-split train_full
SEEDS="42 43 44" bash scripts/run_students.sh "abcd human train" "abcd opus-v2-medium train_full"

# Summaries
py src/report.py                  # -> outputs/report.md
py scripts/build_report_data.py   # -> outputs/report_data.json (numbers used by the report page)
```

`outputs/llm_labels/` already holds every Claude labeling run from the study, so students can be retrained
without spending on the API again. Re-running `llm_label.py` with the same `--name` resumes and only retries
missing or invalid rows.

## Models (`--model`)

| Name | Bedrock model ID | Endpoint |
|---|---|---|
| `opus` | `anthropic.claude-opus-5-5` | bedrock-mantle (Messages API) |
| `sonnet` | `global.anthropic.claude-sonnet-5-5` | bedrock-runtime (not on mantle as of Oct 2026) |
| `haiku` | `global.anthropic.claude-haiku-5-5` | bedrock-runtime (same) |
| `haiku45` | `anthropic.claude-haiku-4-5` | bedrock-mantle |

Bedrock does not support Anthropic's Batch API or structured outputs, so labeling uses real-time calls, the model
replies with the label name only, and the script validates it against the label list.

## Results (test set, mean of 3 seeds)

| Approach | BANKING77 | ABCD |
|---|---|---|
| Student on human labels, full training pool (reference) | 93.1% | 94.1% |
| Opus 5.5 zero-shot, v2 prompt + medium (teacher) | 92.0% | 91.2% |
| **Student on Opus labels, full pool** | **89.6%** | **90.3%** |
| Student (80%) + Opus fallback (20%) | 92.0% | 91.2% |
| Student on 3,000 human labels | 87.7% | 91.7% |
| Sonnet 5.5 zero-shot | 84.5% | 84.4% |

Total API spend for the study: about $127 at list prices.

## Notes

- ABCD conversations are long (max_length 512): default batch 8 with gradient accumulation to 32, so the
  12 GB GPU does not spill into system memory (which makes training ~8× slower).
- Never run two trainings at once; they compete for GPU memory and stall.
- Same-seed reruns differ by about 1 point on the GPU, which is why every configuration runs 3 seeds.
