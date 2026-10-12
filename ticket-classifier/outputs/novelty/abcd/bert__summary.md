# New-issue detection: abcd, bert (3 holdout sets)

Student accuracy on known-intent test tickets: 90.8%. New-intent tickets the student labels with confidence >= 0.9 (never reach the LLM): 10.9% (known intents: 82.0%).

## Per ticket

| Score | AUROC | Recall on new intent at flag threshold | Known tickets flagged |
|---|---|---|---|
| low confidence + kNN general | 0.877 | 72.1% | 16.4% |
| energy score | 0.937 | 87.7% | 15.3% |
| kNN distance, student emb. | 0.958 | 94.5% | 17.3% |
| kNN distance, general emb. | 0.680 | 35.7% | 18.6% |
| LLM says 'none of the above' | – | 46.7% | 0.7% |
| Mahalanobis (student emb.) | 0.956 | 95.1% | 16.9% |
| low confidence (1 - max prob) | 0.929 | 85.2% | 15.4% |

## Streams

100 normal tickets per window; the new intent starts after 4 windows and grows by 1 tickets per window (1.0% of traffic in its first window). Alert size chosen for <= 1% false-alarm windows on streams without a new intent.

| Flag | Cluster on | Alert size | Detected | Complaints before alert (median) | Windows after start | Holdout sets |
|---|---|---|---|---|---|---|
| low confidence (1 - max prob) | general | 4 | 83% | 31 | 7.3 | 3 |
| energy score | general | 4 | 80% | 31 | 7.3 | 3 |
| Mahalanobis (student emb.) | general | 4 | 73% | 27 | 6.8 | 3 |
| kNN distance, general emb. | general | 4 | 41% | 25 | 6.5 | 3 |
| low confidence + kNN general | general | 4 | 51% | 31 | 7.3 | 3 |
| low confidence (1 - max prob) | student | 4 | 100% | 13 | 4.5 | 3 |
| kNN distance, student emb. | student | 4 | 99% | 15 | 5.0 | 3 |
| LLM says 'none of the above' | general | 4 | 7% | 40 | 8.5 | 1 |

Volume baseline (alert when low-confidence tickets in a window exceed the 99th percentile of normal windows, no clustering): detected 94%, median 26 complaints before alert.
