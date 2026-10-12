# New-issue detection: banking77, bert (3 holdout sets)

Student accuracy on known-intent test tickets: 90.0%. New-intent tickets the student labels with confidence >= 0.9 (never reach the LLM): 10.0% (known intents: 79.6%).

## Per ticket

| Score | AUROC | Recall on new intent at flag threshold | Known tickets flagged |
|---|---|---|---|
| low confidence + kNN general | 0.934 | 85.0% | 12.1% |
| energy score | 0.918 | 80.9% | 12.2% |
| kNN distance, student emb. | 0.904 | 75.8% | 13.4% |
| kNN distance, general emb. | 0.890 | 75.0% | 14.4% |
| LLM says 'none of the above' | – | 69.7% | 0.9% |
| Mahalanobis (student emb.) | 0.886 | 72.8% | 14.4% |
| low confidence (1 - max prob) | 0.923 | 82.3% | 12.4% |

## Streams

300 normal tickets per window; the new intent starts after 4 windows and grows by 2 tickets per window (0.7% of traffic in its first window). Alert size chosen for <= 1% false-alarm windows on streams without a new intent.

| Flag | Cluster on | Alert size | Detected | Complaints before alert (median) | Windows after start | Holdout sets |
|---|---|---|---|---|---|---|
| low confidence (1 - max prob) | general | 4 | 100% | 17 | 3.7 | 3 |
| energy score | general | 4 | 100% | 17 | 3.7 | 3 |
| Mahalanobis (student emb.) | general | 4 | 100% | 20 | 4.0 | 3 |
| kNN distance, general emb. | general | 7 | 92% | 23 | 4.3 | 3 |
| low confidence + kNN general | general | 6 | 100% | 17 | 3.7 | 3 |
| low confidence (1 - max prob) | student | 4 | 100% | 20 | 4.0 | 3 |
| kNN distance, student emb. | student | 7 | 96% | 20 | 4.0 | 3 |
| LLM says 'none of the above' | general | 4 | 90% | 36 | 5.5 | 1 |

Volume baseline (alert when low-confidence tickets in a window exceed the 99th percentile of normal windows, no clustering): detected 98%, median 34 complaints before alert.
