from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="AI_", env_file=".env", extra="ignore")

    api_key: str = ""            # shared secret with the .NET API (AI_API_KEY)
    app_version: str = "0.1.0"
    max_content_chars: int = 200_000


settings = Settings()
