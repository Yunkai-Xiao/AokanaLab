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
acting as the customer). Trained in [`bot-detection-slm/`](../../) on the private botdet dataset; the full
evaluation is in [`report/index.html`](../../report/index.html).

## Use

```bash
python src/predict.py --input my_chats.jsonl --output my_scores.jsonl
```

Each input line is `{"id": ..., "context": [{"speaker": "Customer"|"Agent", "text": ...}, ...], "target": "..."}`.
The output is `{"id": ..., "p_ai": ...}`. `src/predict.py` builds the exact prompt the adapter was trained on;
other prompt formats are untested.

How the score is computed: the system + user prompt is rendered with Qwen3.5's chat template
(`add_generation_prompt=True`, thinking off), and `p_ai` is the softmax of the next-token logits of `ai` vs `human`.

## Training

| | |
|---|---|
| base model | Qwen/Qwen3.5-0.8B, bf16 |
| LoRA | r 16, alpha 32, dropout 0.05, every linear layer of the language model (10.8M params) |
| data | balanced 60,000-example subset of botdet `train` (seed 42), prompts up to 768 tokens |
| objective | cross-entropy over the two answer tokens (`human`, `ai`) at the answer position |
| optimisation | AdamW, lr 5e-5, 5% warmup, cosine decay, grad clip 1.0, effective batch 16, 1 epoch (3,750 steps) |
| checkpoint | step 3,500, best of 15 by val AUROC (3,000 balanced val examples) |
| hardware | one RTX 4070 SUPER (12 GB), WSL2, about 1 hour |

## Results

See the report and `outputs/report.md` for every split, recall at 0.1% / 1% FPR and the per-tier and
per-family breakdowns.

## Limits

- The human side of the training data is crowd workers role-playing scripted tasks (2017–2021), not real
  customers. Re-validate on real transcripts before relying on the scores.
- Scores are trained on 50/50 data. Pick the decision threshold on real traffic at the false-positive rate you can
  accept; P(ai) = 0.5 is not a production threshold.
- AI-side training text was generated with Bedrock models; model outputs carry each provider's terms.
