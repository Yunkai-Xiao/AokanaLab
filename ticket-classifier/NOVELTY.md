# New-issue detection: can a new complaint type surface on its own?

Follow-up to the distillation study. Some intents are removed before training. They stand in for a complaint type
that did not exist when the model was built. Then we check whether they get noticed when they start showing up in
traffic.

## Setup

- **Held-out intents.** 8 of 77 for BANKING77 and 6 of 52 for ABCD, picked at random. There are 3 different
  holdout sets per dataset, and each set gets its own student.
- **Student.** ModernBERT-base trained on the Opus labels of the remaining intents, the same recipe as the
  production student. With intents missing, accuracy on known-intent test tickets is 90.0% (BANKING77) and 90.8%
  (ABCD).
- **Novelty score per ticket.**
  - Calibrated low confidence.
  - Energy score.
  - Mahalanobis distance and kNN distance in the student's embedding.
  - kNN distance in a general embedding (bge-base, computed on the customer's turns only).
  - Opus asked to classify with a `none_of_the_above` option. This runs only on tickets below 0.9 confidence,
    which the cascade sends to the LLM anyway.
- **Stream.**
  - Normal traffic arrives in windows of 300 tickets (BANKING77) or 100 (ABCD).
  - After 4 windows, one held-out intent starts to appear. It grows by 2 (or 1) tickets per window, so it starts at
    0.7% (or 1%) of traffic.
  - Each window, flagged tickets from the last 3 windows are clustered with HDBSCAN.
  - A cluster counts as new when its nearest flagged neighbours come mostly from current traffic rather than from
    past traffic. Recurring confusing cases always form clusters, but they have look-alikes in history.
  - The alert size is the smallest that keeps false alarms at or under 1% of windows on streams that contain no
    new intent.
- **Tuning.** All detector settings were chosen on a TF-IDF stand-in for BANKING77 and frozen before the ModernBERT
  runs.

Code: `src/novelty_features.py`, `src/novelty_eval.py`, `src/novelty_llm.py`, `scripts/run_novelty.sh`.
Numbers: `outputs/novelty/<dataset>/bert__summary.md`, and the per-run `results.json` and `cluster_names.json` files.

## Results (mean of 3 holdout sets)

Complaints before alert is the median number of new-type tickets that had arrived when the first correct alert
fired (a cluster at least half made of the new intent).

| Detector | BANKING77 detected | complaints before alert | ABCD detected | complaints before alert |
|---|---|---|---|---|
| Low confidence → cluster on **student** embedding | 100% | 20 | **100%** | **13** |
| Low confidence → cluster on general embedding | **100%** | **17** | 83% | 31 |
| kNN distance (student emb.) → cluster on student emb. | 96% | 20 | 99% | 15 |
| Opus "none of the above" → cluster on general emb. (holdout set 0 only) | 90% | 36 | 7% | 40 |
| Volume only: count low-confidence tickets per window, no clustering | 98% | 34 | 94% | 26 |

On the streams with no new intent, every row stays at or under 1% false-alarm windows, and most are at 0%. For
the low-confidence detectors the alert size sits at its floor of 4, so they could be made more sensitive still.

Per ticket, low confidence alone already separates new-intent tickets well: AUROC 0.92 on BANKING77 and 0.93 on
ABCD. Only 10% of new-intent tickets get labelled with confidence ≥ 0.9, so about 90% of a new issue reaches the
LLM fallback.

**Opus "none of the above"** (holdout set 0):
- It flags 77% of the new-intent tickets it sees on BANKING77 and 53% on ABCD, against about 4% of known-intent
  tickets.
- Over all tickets, including the confident ones it never sees, that is 70% / 47% recall at 0.9% / 0.7% of normal
  tickets flagged.
- It is a very clean signal, but clustering those few tickets on the general embedding did not work on ABCD.
- Spend: $5.86 (BANKING77) and $5.96 (ABCD) at low effort.

**Naming the alerts.** Opus read up to 15 tickets per alerting cluster.
- BANKING77: 7 of 8 names matched the held-out intent. The miss: `topping_up_by_card` was named
  "top_up_methods_and_who_can_top_up".
- ABCD: 4 of 4 matched, for example `account_access.reset_2fa` was named "reset_two_factor_auth_lost_phone".

## What this says

1. **Cluster the low-confidence tickets the cascade already produces, and compare them with history.** A new issue
   surfaced after roughly 13–20 complaints, at about 1% of traffic, with no false alarms. No extra model is needed.
2. **The student's own embedding is good enough for clustering on long dialogues.** The design draft worried that
   classifier embeddings would hide new issues. In this setup they did better than the general embedding on ABCD,
   where bge-base on customer turns is weak (kNN AUROC 0.68). On short BANKING77 queries both work.
3. **Counting volume alone also works at this scale.** It detected 94–98%, but needed about 1.5–2× more complaints.
   It also cannot say what the issue is, and it will lose sensitivity at real scale, where one new issue is a tiny
   share of all low-confidence traffic. Clusters do not have that problem.
4. **The LLM is better used to name and explain alerts than to find them.** Naming is cheap (about $0.10 per
   dataset) and matched 11 of 12 alerts.

## Limits

- **Synthetic novelty.** Held-out intents often have close siblings that stay in training, which makes them
  harder to spot than a genuinely new issue, so this is likely conservative.
- **Small data.** ABCD has only 60–200 tickets per held-out intent, and history comes from a few hundred tickets.
- **Same test data throughout.** Thresholds are set on dev, and the TF-IDF stand-in was used for design choices,
  but the stream draws on the same test set used for the per-ticket numbers.
- **One teacher, one student seed.** The Opus "none of the above" step ran on holdout set 0 only.
