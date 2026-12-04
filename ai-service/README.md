# AI service (FastAPI)

Internal service for NLP tasks. Current implementations are **heuristic stubs** that keep the final API contract.

```bash
python -m venv .venv && source .venv/bin/activate
pip install -r requirements.txt
AI_API_KEY=dev-ai-key uvicorn app.main:app --reload --port 8000
pytest
```

Docs at http://localhost:8000/docs. Contract: ../docs/api/ai-api.md. Strategy: ../docs/ai/ai-strategy.md.
