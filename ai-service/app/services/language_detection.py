"""STUB: stopword heuristic for English vs Kiswahili.

Replace in Phase 3 with an evaluated multilingual model. Sheng is NOT supported and
must be evaluated separately on real Kenyan samples.
"""
import re

EN = {"the", "and", "of", "to", "in", "is", "that", "for", "with", "on", "was", "has", "will", "by", "from"}
SW = {"na", "ya", "wa", "kwa", "ni", "katika", "za", "la", "kuwa", "hii", "huo", "serikali", "alisema", "ametangaza", "kama", "pia"}


def detect_language(text: str) -> tuple[str, float]:
    words = re.findall(r"[a-zA-Z']+", text.lower())
    if not words:
        return "unknown", 0.0
    en = sum(w in EN for w in words)
    sw = sum(w in SW for w in words)
    total = en + sw
    if total == 0:
        return "unknown", 0.0
    lang = "en" if en >= sw else "sw"
    return lang, round(max(en, sw) / total, 2)
