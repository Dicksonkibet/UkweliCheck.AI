from fastapi import APIRouter, Depends

from app.core.security import require_api_key
from app.services import claim_extraction

router = APIRouter(prefix="/models", tags=["models"], dependencies=[Depends(require_api_key)])


@router.get("")
async def list_models() -> list[dict]:
    return [{"name": claim_extraction.MODEL_NAME, "version": claim_extraction.MODEL_VERSION, "task": "claim-extraction", "active": True}]
