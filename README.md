# AokanaLab

Experiments and prototypes. Each project lives in its own folder with its own README, dependencies and results.

| Project | What it is |
|---|---|
| [`ticket-classifier/`](ticket-classifier/) | Distilling Claude Opus 5.5 into a small ModernBERT model that predicts why a customer contacted support; includes the experiment report |
| [`cs-deep-research-teaser/`](cs-deep-research-teaser/) | ~60s English teaser for CS Deep Research, with code-generated visuals and a synthesised score; draft with placeholder data |
| [`bot-detection-slm/`](bot-detection-slm/) | Fine-tuning Qwen3.5-0.8B with LoRA on one RTX 4070 SUPER to tell AI customers from human ones in support chats; beats a char n-gram baseline on every split; includes the report and the adapter |
