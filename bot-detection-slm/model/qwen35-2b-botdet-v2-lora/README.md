---
base_model: Qwen/Qwen3.5-2B
library_name: peft
tags:
- lora
- text-classification
- ai-text-detection
---

# qwen35-2b-botdet-v2-lora

A LoRA adapter for [Qwen/Qwen3.5-2B](https://huggingface.co/Qwen/Qwen3.5-2B) that reads a customer-service chat and
scores whether the **customer** is a human or an AI (an LLM, or an AI agent acting as the customer). One adapter
answers two questions; the system prompt says which:

- **turn**: given the conversation so far, was the target customer message written by an AI?
- **conv**: given the first 8 customer messages (no agent text), is this customer an AI at any point?

Trained in [`bot-detection-slm/`](../../) on all 306,948 rows of the private botdet v2 training set (run `q2b_full`).
The full evaluation is in [`report/v2/index.html`](../../report/v2/index.html).

## Use

Run from `bot-detection-slm/` in WSL or Linux with a CUDA GPU. The base model downloads from Hugging Face on first use.

**turn task.** `src/predict.py` builds the turn prompt:

```bash
python src/predict.py --adapter model/qwen35-2b-botdet-v2-lora --max-len 1024 --input my_chats.jsonl --output my_scores.jsonl
```

Each input line is `{"id": ..., "context": [{"speaker": "Customer"|"Agent", "text": ...}, ...], "target": "..."}`, and
each output line is `{"id": ..., "p_ai": ..., "logit": ...}`.

**conv task.** `src/predict.py` does not build conv prompts yet. From `src/`:

```python
from peft import PeftModel
from slm import Scorer, encode, load_model, load_tokenizer, score

CONV_SYSTEM = ("You are a classifier for customer-service chat transcripts. Decide whether the CUSTOMER who wrote these "
               "messages is a human or an AI system (an LLM or an AI agent acting as the customer) for any part "
               "of the conversation. Answer with exactly one word: human or ai.")

def conv_messages(customer_msgs):
    lines = "\n".join(f"[{i + 1}] {m}" for i, m in enumerate(customer_msgs[:8]))
    return [{"role": "system", "content": CONV_SYSTEM},
            {"role": "user", "content": f"Customer messages in order:\n{lines}\n\nIs the CUSTOMER a human or an AI?"}]

tok = load_tokenizer("Qwen/Qwen3.5-2B")
model = PeftModel.from_pretrained(load_model("Qwen/Qwen3.5-2B"), "../model/qwen35-2b-botdet-v2-lora").merge_and_unload()
scorer = Scorer(model, tok.answer_ids).cuda().eval()
chats = [["I wanna know the return policy", "Bronze", "Okay thanks", "no"]]
logits = score(scorer, [encode(tok, conv_messages(c), 1024) for c in chats], tok.pad_token_id)   # [-2.39]
```

Both prompts must match the training format exactly; other formats are untested.

**How the score is computed.** The system and user prompt are rendered with Qwen3.5's chat template
(`add_generation_prompt=True`, thinking off). `logit` is the next-token logit of `ai` minus that of `human`, and
`p_ai` is its sigmoid. **Set thresholds on `logit`.** The model is confident enough that `p_ai` rounds to exactly 1.0
for many inputs, and those ties hide the strictest thresholds. Scores from the two tasks are not on the same scale,
so pick a threshold per task.

## Training

| | |
|---|---|
| base model | Qwen/Qwen3.5-2B, bf16 |
| LoRA | r 16, alpha 32, dropout 0.05, every linear layer of the language model (16.8M params) |
| data | all 306,948 botdet v2 `train` rows (283,804 turn, 23,144 conv), prompts up to 1,024 tokens (none truncated) |
| objective | cross-entropy over the two answer tokens (`human`, `ai`) at the answer position |
| optimisation | AdamW, lr 5e-5, 5% warmup, cosine decay, grad clip 1.0, effective batch 16, 1 epoch (19,184 steps) |
| checkpoint | step 18,500, best of 39 by the mean of turn and conv val AUROC (1,500 turn + 1,454 conv val rows, balanced) |
| hardware | one RTX 4070 SUPER (12 GB), WSL2, 7.0 h |

## Results

Full test splits. The TF-IDF baseline is a char 1-4-gram logistic regression per task (target message for turn,
customer messages for conv).

| split | task | AUROC | recall @ 0.1% FPR | recall @ 1% FPR | TF-IDF AUROC |
|---|---|---|---|---|---|
| test_id | turn | 0.981 | 56.4% | 74.6% | 0.938 |
| test_heldout_model | turn | 0.971 | 51.0% | 70.9% | 0.928 |
| test_heldout_source | turn | 0.927 | 20.6% | 41.4% | 0.836 |
| test_external | turn | 0.790 | 1.1% | 25.9% | 0.681 |
| test_id_dlgturn | turn | 0.956 | 55.9% | 70.1% | 0.825 |
| test_heldout_model_dlgturn | turn | 0.963 | 67.2% | 77.2% | 0.850 |
| test_heldout_source_dlgturn | turn | 0.932 | 35.9% | 58.0% | 0.737 |
| test_id_conv | conv | 0.988 | 77.4% | 88.2% | 0.962 |
| test_heldout_model_conv | conv | 0.987 | 81.0% | 91.8% | 0.971 |
| test_heldout_source_conv | conv | 0.961 | 48.2% | 75.3% | 0.919 |

`heldout_model` uses generator families never seen in training (Gemma, Nemotron, Palmyra), `heldout_source` an unseen
human dataset (Taskmaster-1), and `test_external` synthetic customers from other groups (SPADE, Frames-synthetic).
Breakdowns by mode, tier and generator family are in the report and [`outputs/v2/report.md`](../../outputs/v2/report.md).

## Limits

- The human side of the training data is crowd workers role-playing scripted tasks (2017–2021), not real customers.
  Re-validate on real transcripts before relying on the scores.
- Scores are trained on 50/50 data. Pick the decision threshold on real traffic at the false-positive rate you can
  accept; `logit` = 0 is not a production threshold. If 1% of customers are AI, 1% FPR at 41% recall means about 70%
  of flags are false alarms.
- Strict thresholds fail on other groups' data: at 0.1% FPR the adapter catches about 1% of `test_external`.
- The conv task only sees the first 8 customer messages. An AI that takes over later is invisible to it, and the
  training data contains such rows labelled `ai` (6–11% of the checkable conv takeover rows).
- Dictation, AAC devices, dyslexia support and people writing with AI help are not in the data; false positives on
  those customers are untested.
- AI-side training text was generated with Bedrock models on an Amazon work account. Keep the adapter private, as
  the dataset is; model outputs carry each provider's terms.
