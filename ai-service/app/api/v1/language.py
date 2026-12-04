from fastapi import APIRouter, Depends

from app.core.security import require_api_key
from app.schemas.analysis import LanguageRequest, LanguageResponse
from app.services.language_detection import detect_language

router = APIRouter(prefix="/language", tags=["language"], dependencies=[Depends(require_api_key)])


@router.post("/detect", response_model=LanguageResponse)
async def detect(req: LanguageRequest) -> LanguageResponse:
    lang, conf = detect_language(req.text)
    return LanguageResponse(language=lang, confidence=conf)
