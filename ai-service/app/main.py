from fastapi import FastAPI

from app.api.v1 import claims, language, models
from app.core.config import settings

app = FastAPI(title="UkweliCheck AI Service", version=settings.app_version,
              description="Internal AI service. Not exposed to the public internet.")

app.include_router(claims.router, prefix="/api/v1")
app.include_router(language.router, prefix="/api/v1")
app.include_router(models.router, prefix="/api/v1")


@app.get("/health", tags=["system"])
async def health() -> dict:
    return {"status": "ok", "version": settings.app_version}
