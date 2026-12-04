from pydantic import BaseModel, Field

from app.core.config import settings


class LanguageRequest(BaseModel):
    text: str = Field(min_length=1, max_length=settings.max_content_chars)


class LanguageResponse(BaseModel):
    language: str          # "en" | "sw" | "unknown"
    confidence: float      # confidence in the language guess only


class ExtractRequest(BaseModel):
    article_id: str | None = None
    language: str | None = None
    content: str = Field(min_length=1, max_length=settings.max_content_chars)


class CandidateClaim(BaseModel):
    text: str
    normalized_text: str
    confidence: float      # confidence this is a checkable claim. NOT a truth score.
    start_position: int
    end_position: int
    claim_type: str = "factual"


class ExtractResponse(BaseModel):
    article_id: str | None
    language: str
    model_name: str
    model_version: str
    claims: list[CandidateClaim]
