"""STUB: rule-based candidate claim extraction.

Keeps the real contract (text, normalized text, positions, confidence) so the .NET side
can be built against it. Swap the internals for a model in Phase 3.
Article text is treated strictly as DATA. It is never interpreted as instructions.
"""
import re

from app.schemas.analysis import CandidateClaim

MODEL_NAME = "rule-based-stub"
MODEL_VERSION = "0.1.0"

SENTENCE_RE = re.compile(r"[^.!?\n]+[.!?]?")
CUES = re.compile(
    r"\b(announced|said|says|will|has|have|according to|percent|million|billion|"
    r"increase[ds]?|decrease[ds]?|alisema|ametangaza|asilimia|milioni)\b|\d|%",
    re.IGNORECASE,
)


def normalize(text: str) -> str:
    return re.sub(r"\s+", " ", text).strip().rstrip(".!?")


def extract_claims(content: str) -> list[CandidateClaim]:
    seen: set[str] = set()
    claims: list[CandidateClaim] = []
    for m in SENTENCE_RE.finditer(content):
        raw = m.group(0)
        sentence = raw.strip()
        if len(sentence.split()) < 5 or sentence.endswith("?"):
            continue
        hits = len(CUES.findall(sentence))
        if hits == 0:
            continue
        norm = normalize(sentence)
        key = norm.lower()
        if key in seen:                 # de-duplicate inside one article
            continue
        seen.add(key)
        start = m.start() + (len(raw) - len(raw.lstrip()))
        claims.append(
            CandidateClaim(
                text=sentence,
                normalized_text=norm,
                confidence=round(min(0.5 + 0.15 * hits, 0.95), 2),
                start_position=start,
                end_position=start + len(sentence),
            )
        )
    return claims
