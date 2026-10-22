# How our numbers compare with published results

Researched 2026-10-22. There is no shared benchmark for "is this customer-service customer an AI", so no single
industry accuracy figure exists for this task. The table collects the closest published results; metrics differ
between sources, so read them as context, not as a leaderboard.

## Our task is short text

Target messages are single customer turns.

| split | median words | 90th percentile | under 50 words | 10 words or fewer |
|---|---|---|---|---|
| test_id | 8 | 17 | 100% | 68% |
| test_heldout_source | 7 | 15 | 100% | 74% |
| test_external | 16 | 29 | 99.6% | 27% |

Most published detector accuracy figures are measured on passages of 50+ words (essays, articles, reviews), where
detection is much easier.

## Published results

| source | setting | result |
|---|---|---|
| RAID benchmark (Dugan et al., ACL 2024) | long text, 11 generators, 12 detectors, threshold set at 5% FPR | without attacks, average accuracy is 85.0% for Originality, 79.6% for Binoculars, 66.5% for GPTZero (Table 6). Few detectors can operate below 1% FPR; changing the generator, decoding strategy or repetition penalty can cause up to 95%+ error. |
| Jabarian & Imas, UChicago Booth (BFI WP 2025-116, independent) | 1,992 passages, 6 genres, GPT-4.1 / Claude Opus 4 / Claude Sonnet 4 / Gemini 2.0 Flash | Pangram: near-zero FPR and FNR, AUROC ≈ 1, holds up on "stubs" under 50 words. OriginalityAI and GPTZero: good on longer text but not suitable for stubs, and vulnerable to "humanizer" tools. RoBERTa-base: unsuitable for high-stakes use. |
| SPADE (Li et al., LLMSEC 2025), the source of our `test_external` | synthetic users in customer-service dialogues (MultiWOZ / ABCD style), 8 detectors | macro-F1 with only 1 user utterance: 0.63–0.91 depending on the generation framework; with 4 utterances: 0.80–0.98. Training on one framework and testing on another: F1 0.73 (0.86 with two training frameworks). RoBERTa out of distribution: 0.42–0.61. |
| Jones & Bergen (2025), three-party Turing test | humans judge after 5-minute chats | GPT-4.5 with a humanlike persona was picked as the human 73% of the time, more often than the real human. Human review alone does not catch good AI customers. |
| SemEval-2024 Task 8 | multi-domain, multi-generator binary detection, 126 monolingual teams | the best systems in every subtask used LLMs. |

## Ours

Released model: Qwen3.5-0.8B + LoRA trained on all 254k examples. Recall is the share of AI messages flagged when 1% or
0.1% of human messages may be flagged.

| split | AUROC | recall @ 1% FPR | recall @ 0.1% FPR | TF-IDF baseline AUROC |
|---|---|---|---|---|
| test_id | 0.979 | 72.9% | 52.4% | 0.939 |
| test_heldout_model | 0.969 | 71.0% | 50.5% | 0.926 |
| test_heldout_source | 0.927 | 43.0% | 18.6% | 0.838 |
| test_external (SPADE + Frames) | 0.719 | 27.7% | 13.4% | 0.655 |

## What it means

1. **In-distribution we are at the level of the best published single-turn results.** SPADE's best in-domain
   single-utterance F1 is 0.91; we work with shorter messages and report recall at a strict 1% FPR.
2. **The external gap is the field-wide pattern, not ours alone.** RAID and SPADE both find that detectors lose much of
   their accuracy on unseen generators or data sources; SPADE's own cross-framework F1 is about 0.73. Our 0.719 AUROC on
   SPADE + Frames, never seen in training, is in line with that.
3. **Short text is where commercial detectors stop promising much.** The Booth study found only Pangram holds up under
   50 words; nearly all of our messages are under 20.
4. **Industry AI-agent detection is not text-only.** Bot-management vendors combine network, browser and behavioral
   signals (TLS and browser fingerprints, mouse and timing patterns). That evidence is mostly vendor-authored, so it is
   weaker than the papers above. A text classifier like ours is best used as one layer next to those signals.
5. **Score whole conversations, not single turns.** SPADE shows accuracy rising steadily from 1 to 4 customer
   utterances. Aggregating per-turn scores over a conversation should help in production. Our dataset cannot measure
   this, because only the target turn of each dialogue is AI-written.

## Sources

- Dugan et al., *RAID: A Shared Benchmark for Robust Evaluation of Machine-Generated Text Detectors*, ACL 2024. https://arxiv.org/abs/2405.07940
- Jabarian & Imas, *Artificial Writing and Automated Detection*, BFI Working Paper 2025-116 (also NBER w34223). https://bfi.uchicago.edu/wp-content/uploads/2025/09/BFI_WP_2025-116.pdf
- Li, Yuan, Han & Leckie, *SPADE: Structured Prompting Augmentation for Dialogue Enhancement in Machine-Generated Text Detection*, LLMSEC 2025. https://arxiv.org/abs/2503.15044
- Jones & Bergen, *Large Language Models Pass the Turing Test*, 2025. https://arxiv.org/abs/2503.23674
- Wang et al., *SemEval-2024 Task 8: Multidomain, Multimodel and Multilingual Machine-Generated Text Detection*. https://aclanthology.org/2024.semeval-1.279
- *Detecting AI-Generated Text: Factors Influencing Detectability with Current Methods*, 2024. https://arxiv.org/abs/2406.15583
- cside, *Best AI bot / agent detection tools 2026* (vendor blog, used only for the signal-layer description). https://cside.com/blog/best-ai-bot-agent-detection-tools-2026
