# Local reproduction results

Date: 2026-11-03 (user timezone).

## Exact patch reconstruction

The two edited tensors match the authors' SHA-256 hashes. All 320 text-model tensors were read back and verified in both checkpoints. Exactly 130,188 bfloat16 entries changed; the cached original was not modified.

## Fresh paired inference

Scope: exploratory subset; not full paper replication. 16 questions, 1 sample(s) per question, 32,768 maximum output tokens. All recorded protocol fields match between arms.

| Metric | Base | Published p50c patch |
|---|---:|---:|
| Correct answers | 2/16 (12.50%) | 9/16 (56.25%) |
| Hit token limit | 14/16 (87.50%) | 7/16 (43.75%) |
| Mean output tokens | 29,798.0 | 23,720.2 |
| Generation and grading seconds | 583.2 | 439.4 |

Paired outcomes: 7 wrong-to-correct and 0 correct-to-wrong samples.

## Limits

This checks the effect of the released edit, not autonomous discovery. A small subset cannot establish the published MATH-500 7.9% to 48.1% result. No GSM8K, IFEval or full-regression claim is made. Hitting the token limit is a length measure, not a direct loop detector. Runtime and GPU differences can alter sampling.

Inputs, versions, per-run protocols, complete generated text and machine-readable summaries are retained under `results/`. See `README.md` for commands and pinned source revisions.

## Per-question outcomes (first sample)

| Question | Base correct | Edited correct | Base tokens | Edited tokens |
|---|---:|---:|---:|---:|
| `test/prealgebra/1840.json` | 0 | 0 | 32,768 | 32,768 |
| `test/geometry/178.json` | 0 | 1 | 32,768 | 23,444 |
| `test/precalculus/1313.json` | 0 | 1 | 32,768 | 28,774 |
| `test/algebra/2253.json` | 1 | 1 | 10,975 | 11,888 |
| `test/intermediate_algebra/2046.json` | 0 | 1 | 32,768 | 23,585 |
| `test/precalculus/1300.json` | 0 | 0 | 32,768 | 32,768 |
| `test/number_theory/753.json` | 0 | 0 | 32,768 | 32,768 |
| `test/precalculus/580.json` | 0 | 1 | 32,768 | 4,078 |
| `test/algebra/2551.json` | 0 | 1 | 32,768 | 1,678 |
| `test/number_theory/634.json` | 0 | 0 | 32,768 | 32,768 |
| `test/algebra/791.json` | 0 | 1 | 32,768 | 32,289 |
| `test/intermediate_algebra/2152.json` | 0 | 0 | 32,768 | 32,768 |
| `test/counting_and_probability/116.json` | 1 | 1 | 7,041 | 6,423 |
| `test/intermediate_algebra/1407.json` | 0 | 0 | 32,768 | 32,768 |
| `test/prealgebra/1743.json` | 0 | 0 | 32,768 | 32,768 |
| `test/algebra/776.json` | 0 | 1 | 32,768 | 17,988 |

## Grading validation

Five extraction/equivalence tests passed. The local grader also matched all 40 checked published first-sample answers (20 original, 20 edited), with zero discrepancies; see `results/reference-grading-check.json`.
