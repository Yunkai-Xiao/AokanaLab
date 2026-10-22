"""Qwen3.5 as a human-vs-AI scorer: prompt encoding, model loading, LoRA and batched scoring.

The model reads the sft prompt rendered with add_generation_prompt=True, and the score is
P(ai) = softmax(logit[ai], logit[human]) at the answer position, as the dataset README specifies.
Only the hidden state of the last prompt token goes through the two lm_head rows, so the full
vocabulary logits are never computed.
"""
from __future__ import annotations

import random

import torch
from torch import nn
from transformers import AutoModelForCausalLM, AutoModelForImageTextToText, AutoTokenizer

ANSWERS = ("human", "ai")
EXCLUDE_MODULES = ("visual", "lm_head", "mtp")


def load_tokenizer(model_id: str):
    tok = AutoTokenizer.from_pretrained(model_id)
    ids = [tok.encode(a, add_special_tokens=False) for a in ANSWERS]
    assert all(len(i) == 1 for i in ids), f"answers are not single tokens: {ids}"
    tok.answer_ids = [i[0] for i in ids]
    return tok


def encode(tok, messages: list[dict], max_len: int) -> list[int]:
    """Token ids of the system + user prompt followed by the assistant generation prompt."""
    prompt = tok.apply_chat_template(messages[:2], tokenize=False, add_generation_prompt=True,
                                     enable_thinking=False)
    ids = tok(prompt, add_special_tokens=False)["input_ids"]
    if len(ids) > max_len:
        # Keep the end: the target message and the question sit at the end of the prompt.
        ids = ids[:8] + ids[-(max_len - 8):]
    return ids


def label_of(messages: list[dict]) -> int:
    return ANSWERS.index(messages[2]["content"].strip())


def load_model(model_id: str, dtype=torch.bfloat16):
    try:
        model = AutoModelForCausalLM.from_pretrained(model_id, dtype=dtype)
    except (ValueError, KeyError):
        model = AutoModelForImageTextToText.from_pretrained(model_id, dtype=dtype)
    return model


def lora_target_modules(model) -> list[str]:
    """Full names of every Linear in the language model (not the vision tower, lm_head or MTP head)."""
    return [name for name, mod in model.named_modules()
            if isinstance(mod, nn.Linear) and not any(x in name.split(".") or name.startswith(x)
                                                      for x in EXCLUDE_MODULES)]


class Scorer(nn.Module):
    """Wraps a (possibly PEFT-wrapped) Qwen3.5 model; forward returns the ai-vs-human logit."""

    def __init__(self, model, answer_ids: list[int]):
        super().__init__()
        self.model = model
        base = model.get_base_model() if hasattr(model, "get_base_model") else model
        self.backbone = base.model  # Qwen3_5Model (text + vision) or the text model
        w = base.lm_head.weight.detach()[answer_ids].float()
        self.register_buffer("direction", (w[1] - w[0]).clone(), persistent=False)

    def forward(self, input_ids: torch.Tensor, attention_mask: torch.Tensor) -> torch.Tensor:
        out = self.backbone(input_ids=input_ids, attention_mask=attention_mask, use_cache=False)
        h = out.last_hidden_state
        last = attention_mask.sum(1) - 1  # right padding: last real token is the answer position
        h_last = h[torch.arange(h.size(0), device=h.device), last].float()
        return h_last @ self.direction


def collate(batch_ids: list[list[int]], pad_id: int, device) -> tuple[torch.Tensor, torch.Tensor]:
    n = max(len(x) for x in batch_ids)
    ids = torch.full((len(batch_ids), n), pad_id, dtype=torch.long)
    mask = torch.zeros((len(batch_ids), n), dtype=torch.long)
    for i, x in enumerate(batch_ids):
        ids[i, :len(x)] = torch.tensor(x)
        mask[i, :len(x)] = 1
    return ids.to(device), mask.to(device)


def length_batches(lengths: list[int], batch_size: int, shuffle: bool, seed: int = 0,
                   pool: int = 64) -> list[list[int]]:
    """Index batches of similar length. With shuffle, sorting happens inside random pools of batches."""
    idx = list(range(len(lengths)))
    rng = random.Random(seed)
    if shuffle:
        rng.shuffle(idx)
        chunks = [idx[i:i + batch_size * pool] for i in range(0, len(idx), batch_size * pool)]
        batches = []
        for c in chunks:
            c.sort(key=lambda i: lengths[i])
            batches += [c[i:i + batch_size] for i in range(0, len(c), batch_size)]
        rng.shuffle(batches)
        return batches
    idx.sort(key=lambda i: lengths[i])
    return [idx[i:i + batch_size] for i in range(0, len(idx), batch_size)]


@torch.no_grad()
def score(scorer: Scorer, encoded: list[list[int]], pad_id: int, batch_size: int = 8,
          max_tokens: int = 4096) -> list[float]:
    """logit(ai) - logit(human) for each encoded prompt; P(ai) is its sigmoid.

    Rank by the logit, not by P(ai): a confident model pushes many logits past ~17, where float32 sigmoid
    returns exactly 1.0, and a large tie at 1.0 that includes a few humans hides the low-FPR end of the ROC.
    Batches are length-sorted and capped at max_tokens padded tokens.

    Small batches on purpose: at batch 32 / 12k tokens the allocator reserved all 12 GB on an RTX 4070 SUPER,
    Windows spilled into shared memory and throughput fell from ~110 to ~14 ex/s (scripts/bench_score.py).
    """
    was_training = scorer.training
    scorer.eval()
    device = scorer.direction.device
    order = sorted(range(len(encoded)), key=lambda i: len(encoded[i]))
    out = [0.0] * len(encoded)
    i = 0
    while i < len(order):
        j = i + 1
        while j < len(order) and j - i < batch_size and (j - i + 1) * len(encoded[order[j]]) <= max_tokens:
            j += 1
        chunk = order[i:j]
        ids, mask = collate([encoded[k] for k in chunk], pad_id, device)
        with torch.autocast("cuda", dtype=torch.bfloat16):
            logit = scorer(ids, mask)
        for k, z in zip(chunk, logit.tolist()):
            out[k] = z
        i = j
    scorer.train(was_training)
    return out
