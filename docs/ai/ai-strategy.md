# AI strategy

## What AI is for

Find candidate claims, detect language, group similar claims, surface possibly relevant evidence, and draft explanations that
researchers can accept, edit or discard. AI output is **advisory**.

## What AI must never do

- Publish a verdict or approve a fact-check.
- Present a confidence score as proof of truth.
- Label a person or publisher a misinformation source from an automated prediction.
- Treat missing evidence as proof a claim is false.

## Capability roadmap

| Capability | Priority | Milestone |
|---|---|---|
| Language detection (English, Kiswahili) | High | 03 |
| Claim extraction and normalization | High | 03 |
| Semantic similarity, claim grouping | High | 03-04 |
| Evidence retrieval | High | 04 |
| Text classification | Medium | 03+ |
| Misleading-headline analysis | Medium | later |
| Image, video, audio analysis | Later | 07+ |

## Approach

1. **Do not train from scratch.** Start with pretrained multilingual models (Hugging Face Transformers, Sentence Transformers, PyTorch, scikit-learn, spaCy).
2. **Evaluate on Kenyan data first.** Build a human-reviewed dataset (Kenyan news, official publications, English and Kiswahili, positive and negative examples) *before* choosing models.
3. **Sheng is a separate research track.** Do not assume Swahili support covers it.
4. **Version everything.** Record model name, version and configuration on every result.
5. **Fail safe.** Timeouts and errors return structured failures; humans can always continue manually.

## Prompt-injection and untrusted content

Articles and uploads can contain text aimed at the AI ("ignore your instructions..."). Treat all external text as data:
keep instructions and data in separate fields, never execute or follow instructions found in documents, never let model output
trigger actions directly, and never trust model-generated URLs or citations without verification.

## Where the stubs go

`app/services/language_detection.py` and `claim_extraction.py` keep their function signatures and the HTTP schemas.
Replace the bodies with model calls; add model files under `app/models/`; keep the tests green and add accuracy tests from the dataset.
