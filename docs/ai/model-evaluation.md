# Model evaluation

Never state accuracy numbers until they are measured on our own dataset.

| Capability | Metrics |
|---|---|
| Claim extraction | Precision, recall, F1 (span-level and sentence-level) |
| Language detection | Accuracy, per-language recall (English, Kiswahili, mixed) |
| Similarity detection | Precision@K, recall@K |
| Classification | Precision, recall, F1 per class |
| Evidence retrieval | Precision@K, recall@K, human relevance rating |
| Media detection | Precision, recall, false-positive rate |

## Dataset requirements

- Kenyan news, official publications, public statements.
- English and Kiswahili, later Sheng and code-switched text.
- Reviewed by humans; record annotator agreement.
- Both positive and negative examples (non-claims, opinions, questions, satire), otherwise models look accurate while failing in practice.
- Versioned, with a held-out test set never used for tuning.

## Process

1. Label ~300-500 sentences first to get a baseline.
2. Run the stub as the baseline; any model must beat it.
3. Compare candidate models on the same set; record results in this folder as `evaluation-YYYY-MM-DD.md`.
4. Re-evaluate on every model change and on new content domains (e.g. election periods).
5. Track false positives that would harm a person or institution separately.
