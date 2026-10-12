# Results

Scored against the official human-labeled test set. Students: mean ± std over seeds.
ECE = expected calibration error (lower is better), after temperature scaling on either the dev set
with the training label source, or 300 human-labeled dev rows (the 'semi-gold' review set).
Coverage / acc: share of test tickets with calibrated (human-300) confidence ≥ 0.9, and accuracy on them.

## banking77

### Students (trained classifiers)

| Method | Train labels | Split | n_train | Seeds | Acc % | Macro-F1 % | ECE (train-label calib) | ECE (human-300 calib) | Coverage / acc @≥0.9 % | Latency ms |
|---|---|---|---|---|---|---|---|---|---|---|
| ModernBERT-base | human | train | 3000 | 3 | 87.7 ± 0.9 | 87.7 ± 0.9 | 0.016 ± 0.003 | 0.016 ± 0.003 | 71.4 ± 1.3 / 97.6 ± 0.4 | 23 |
| ModernBERT-base | human | train_full | 9503 | 3 | 93.1 ± 0.4 | 93.1 ± 0.5 | 0.012 ± 0.002 | 0.012 ± 0.003 | 84.0 ± 0.6 / 98.4 ± 0.1 | 29 |
| ModernBERT-base | opus | train | 3000 | 3 | 82.8 ± 0.6 | 82.3 ± 0.6 | 0.046 ± 0.004 | 0.030 ± 0.003 | 58.9 ± 1.0 / 95.2 ± 0.1 | 25 |
| ModernBERT-base | opus-v2-medium | train | 3000 | 3 | 86.5 ± 0.3 | 86.4 ± 0.3 | 0.044 ± 0.002 | 0.030 ± 0.003 | 67.2 ± 1.0 / 95.9 ± 0.1 | 18 |
| ModernBERT-base | opus-v2-medium | train_full | 9503 | 3 | 89.6 ± 0.1 | 89.5 ± 0.1 | 0.054 ± 0.002 | 0.022 ± 0.001 | 76.6 ± 0.3 / 95.7 ± 0.3 | 25 |
| ModernBERT-base | opus-v2-medium ∩ sonnet-v2-medium | train_full | 8926 | 3 | 89.0 ± 0.1 | 88.9 ± 0.2 | 0.052 ± 0.003 | 0.023 ± 0.003 | 73.4 ± 1.6 / 95.7 ± 0.4 | 19 |
| TF-IDF + LogReg | human | train | 3000 | 1 | 82.2 | 82.3 | – | – | – | <1 |
| TF-IDF + LogReg | human | train_full | 9503 | 1 | 89.0 | 89.0 | – | – | – | <1 |
| TF-IDF + LogReg | opus | train | 3000 | 1 | 76.1 | 75.6 | – | – | – | <1 |
| TF-IDF + LogReg | opus-v2-medium | train | 3000 | 1 | 79.7 | 79.7 | – | – | – | <1 |
| TF-IDF + LogReg | opus-v2-medium | train_full | 9503 | 1 | 85.6 | 85.6 | – | – | – | <1 |

### Zero-shot LLMs (on the test_llm subset)

| Model / prompt / effort | Acc % | Macro-F1 % | n | Cost per 1k tickets |
|---|---|---|---|---|
| Claude haiku | 78.9 | 77.4 | 1000 | $0.03 |
| Claude haiku45 | 76.1 | 73.9 | 1000 | $1.12 |
| Claude opus-v1-medium | 89.3 | 89.1 | 1000 | $1.27 |
| Claude opus-v2-low | 91.7 | 91.7 | 1000 | $1.92 |
| Claude opus-v2-medium | 92.0 | 92.0 | 1000 | $2.34 |
| Claude opus | 88.3 | 87.9 | 1000 | $0.75 |
| Claude sonnet | 84.5 | 83.5 | 1000 | $0.51 |

## abcd

### Students (trained classifiers)

| Method | Train labels | Split | n_train | Seeds | Acc % | Macro-F1 % | ECE (train-label calib) | ECE (human-300 calib) | Coverage / acc @≥0.9 % | Latency ms |
|---|---|---|---|---|---|---|---|---|---|---|
| ModernBERT-base | human | train | 3000 | 3 | 91.7 ± 0.4 | 89.3 ± 0.5 | 0.021 ± 0.004 | 0.021 ± 0.002 | 80.2 ± 0.8 / 98.0 ± 0.1 | 21 |
| ModernBERT-base | human | train_full | 8034 | 3 | 94.1 ± 0.3 | 93.2 ± 0.4 | 0.014 ± 0.002 | 0.013 ± 0.001 | 86.7 ± 1.2 / 98.1 ± 0.2 | 28 |
| ModernBERT-base | opus | train | 3000 | 3 | 85.2 ± 0.6 | 82.4 ± 0.7 | 0.077 ± 0.008 | 0.027 ± 0.006 | 61.2 ± 2.4 / 94.9 ± 0.4 | 29 |
| ModernBERT-base | opus-v2-medium | train | 3000 | 3 | 89.0 ± 0.8 | 86.0 ± 0.7 | 0.053 ± 0.003 | 0.023 ± 0.004 | 73.0 ± 2.5 / 95.7 ± 0.5 | 21 |
| ModernBERT-base | opus-v2-medium | train_full | 8030 | 3 | 90.3 ± 0.3 | 89.1 ± 0.6 | 0.062 ± 0.002 | 0.023 ± 0.003 | 79.4 ± 1.6 / 95.9 ± 0.2 | 21 |
| ModernBERT-base | opus-v2-medium ∩ sonnet-v2-medium | train_full | 7617 | 3 | 89.3 ± 0.5 | 87.2 ± 0.9 | 0.069 ± 0.001 | 0.022 ± 0.002 | 77.8 ± 2.5 / 95.7 ± 0.5 | 22 |
| TF-IDF + LogReg | human | train | 3000 | 1 | 88.5 | 83.1 | – | – | – | <1 |
| TF-IDF + LogReg | human | train_full | 8034 | 1 | 91.3 | 89.0 | – | – | – | <1 |
| TF-IDF + LogReg | opus | train | 3000 | 1 | 83.8 | 79.4 | – | – | – | <1 |
| TF-IDF + LogReg | opus-v2-medium | train | 3000 | 1 | 86.2 | 80.7 | – | – | – | <1 |
| TF-IDF + LogReg | opus-v2-medium | train_full | 8030 | 1 | 88.6 | 85.8 | – | – | – | <1 |

### Zero-shot LLMs (on the test_llm subset)

| Model / prompt / effort | Acc % | Macro-F1 % | n | Cost per 1k tickets |
|---|---|---|---|---|
| Claude haiku | 81.6 (coarse 88.8) | 77.4 | 1004 | $0.06 |
| Claude haiku45 | 81.8 (coarse 89.0) | 75.2 | 1004 | $1.71 |
| Claude opus-v1-medium | 86.3 (coarse 91.7) | 83.2 | 1004 | $2.61 |
| Claude opus-v2-low | 90.9 (coarse 94.4) | 89.3 | 1004 | $3.39 |
| Claude opus-v2-medium | 91.2 (coarse 94.3) | 89.0 | 1004 | $3.73 |
| Claude opus | 86.5 (coarse 91.6) | 84.3 | 1004 | $2.13 |
| Claude sonnet | 84.4 (coarse 90.8) | 81.4 | 1004 | $1.26 |
