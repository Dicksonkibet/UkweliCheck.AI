from fastapi import APIRouter, Depends

from app.core.security import require_api_key
from app.schemas.analysis import ExtractRequest, ExtractResponse
from app.services import claim_extraction as svc
from app.services.language_detection import detect_language

router = APIRouter(prefix="/claims", tags=["claims"], dependencies=[Depends(require_api_key)])


@router.post("/extract", response_model=ExtractResponse)
async def extract(req: ExtractRequest) -> ExtractResponse:
    language = req.language or detect_language(req.content)[0]
    return ExtractResponse(
        article_id=req.article_id,
        language=language,
        model_name=svc.MODEL_NAME,
        model_version=svc.MODEL_VERSION,
        claims=svc.extract_claims(req.content),
    )
