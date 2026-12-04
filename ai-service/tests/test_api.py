import os

os.environ["AI_API_KEY"] = "test-key"

from fastapi.testclient import TestClient  # noqa: E402

from app.core.config import settings  # noqa: E402
from app.main import app  # noqa: E402

settings.api_key = "test-key"
client = TestClient(app)
H = {"X-API-Key": "test-key"}


def test_health_is_open():
    assert client.get("/health").json()["status"] == "ok"


def test_requires_api_key():
    assert client.post("/api/v1/language/detect", json={"text": "hello"}).status_code == 401


def test_language_detection():
    en = client.post("/api/v1/language/detect", json={"text": "The government has announced a new policy for the country."}, headers=H).json()
    sw = client.post("/api/v1/language/detect", json={"text": "Serikali ametangaza sera mpya na wananchi wa Kenya pia"}, headers=H).json()
    assert en["language"] == "en"
    assert sw["language"] == "sw"


def test_claim_extraction_positions_and_dedup():
    text = "The government announced a new education policy. Nice weather today. The government announced a new education policy."
    r = client.post("/api/v1/claims/extract", json={"article_id": "a1", "content": text}, headers=H).json()
    assert len(r["claims"]) == 1
    c = r["claims"][0]
    assert text[c["start_position"]:c["end_position"]] == c["text"]
    assert 0 < c["confidence"] <= 1


def test_rejects_empty_content():
    assert client.post("/api/v1/claims/extract", json={"content": ""}, headers=H).status_code == 422
