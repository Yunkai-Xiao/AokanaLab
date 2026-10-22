---
base_model: Qwen/Qwen3.5-0.8B
library_name: peft
tags:
- lora
- text-classification
- ai-text-detection
---

# qwen35-0.8b-botdet-lora

A LoRA adapter for [Qwen/Qwen3.5-0.8B](https://huggingface.co/Qwen/Qwen3.5-0.8B) that reads a customer-service chat
and scores whether the **target customer message** was written by a human or by an AI (an LLM, or an AI agent
acting as the customer). Trained in [`bot-detection-slm/`](../../) on all of the private botdet training set (run
`q08b_full`); the full evaluation is in [`report/index.html`](../../report/index.html).

## Use

```bash
python src/predict.py --input my_chats.jsonl --output my_scores.jsonl
```

Each input line is `{"id": ..., "context": [{"speaker": "Customer"|"Agent", "text": ...}, ...], "target": "..."}`.
The output is `{"id": ..., "p_ai": ..., "logit": ...}`. `src/predict.py` builds the exact prompt the adapter was
trained on; other prompt formats are untested.

How the score is computed: the system + user prompt is rendered with Qwen3.5's chat template
(`add_generation_prompt=True`, thinking off); `logit` is the next-token logit of `ai` minus that of `human`, and
`p_ai` is its sigmoid. **Set thresholds on `logit`**: the model is confident enough that `p_ai` rounds to exactly
1.0 for many messages, and those ties hide the strictest thresholds.

## Training

| | |
|---|---|
| base model | Qwen/Qwen3.5-0.8B, bf16 |
| LoRA | r 16, alpha 32, dropout 0.05, every linear layer of the language model (10.8M params) |
| data | all 254,486 botdet `train` examples, prompts up to 768 tokens |
| objective | cross-entropy over the two answer tokens (`human`, `ai`) at the answer position |
| optimisation | AdamW, lr 5e-5, 5% warmup, cosine decay, grad clip 1.0, effective batch 16, 1 epoch (15,905 steps) |
| checkpoint | step 15,500, best of 32 by val AUROC (3,000 balanced val examples) |
| hardware | one RTX 4070 SUPER (12 GB), WSL2, 3 h 39 min |

## Results

| split | AUROC | recall @ 0.1% FPR | recall @ 1% FPR | TF-IDF baseline AUROC |
|---|---|---|---|---|
| test_id | 0.979 | 52.4% | 72.9% | 0.939 |
| test_heldout_model | 0.969 | 50.5% | 71.0% | 0.926 |
| test_heldout_source | 0.927 | 18.6% | 43.0% | 0.838 |
| test_external | 0.719 | 13.4% | 27.7% | 0.655 |

Per-tier and per-family breakdowns are in the report and `outputs/report.md`.

## Limits

- The human side of the training data is crowd workers role-playing scripted tasks (2017–2021), not real
  customers. Re-validate on real transcripts before relying on the scores.
- Scores are trained on 50/50 data. Pick the decision threshold on real traffic at the false-positive rate you can
  accept; `p_ai` = 0.5 is not a production threshold.
- Other authors' synthetic customers (SPADE, Frames-synthetic) are much harder (0.719 AUROC).
- AI-side training text was generated with Bedrock models; model outputs carry each provider's terms.
