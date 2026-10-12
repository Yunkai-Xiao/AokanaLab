# New-issue detection: banking77, tfidf (3 holdout sets)

Student accuracy on known-intent test tickets: 86.3%. New-intent tickets the student labels with confidence >= 0.9 (never reach the LLM): 5.8% (known intents: 49.6%).

## Per ticket

| Score | AUROC | Recall on new intent at flag threshold | Known tickets flagged |
|---|---|---|---|
| low confidence + kNN general | 0.859 | 54.2% | 10.1% |
| energy score | 0.795 | 48.2% | 12.5% |
| kNN distance, student emb. | 0.692 | 27.9% | 11.1% |
| kNN distance, general emb. | 0.773 | 42.1% | 11.1% |
| Mahalanobis (student emb.) | 0.670 | 32.5% | 15.3% |
| low confidence (1 - max prob) | 0.866 | 62.6% | 11.6% |

## Streams

300 normal tickets per window; the new intent starts after 4 windows and grows by 2 tickets per window (0.7% of traffic in its first window). Alert size chosen for <= 1% false-alarm windows on streams without a new intent.

| Flag | Cluster on | Alert size | Detected | Complaints before alert (median) | Windows after start | Holdout sets |
|---|---|---|---|---|---|---|
| low confidence (1 - max prob) | general | 4 | 91% | 51 | 6.7 | 3 |
| energy score | general | 5 | 68% | 48 | 6.3 | 3 |
| Mahalanobis (student emb.) | general | 7 | 52% | 64 | 7.5 | 3 |
| kNN distance, general emb. | general | 4 | 75% | 47 | 6.3 | 3 |
| low confidence + kNN general | general | 4 | 82% | 43 | 6.0 | 3 |
| low confidence (1 - max prob) | student | 4 | 81% | 56 | 7.0 | 3 |
| kNN distance, student emb. | student | 4 | 28% | 81 | 8.5 | 3 |

Volume baseline (alert when low-confidence tickets in a window exceed the 99th percentile of normal windows, no clustering): detected 92%, median 47 complaints before alert.
