from datetime import date
from typing import Literal

from fastapi import FastAPI
from pydantic import BaseModel, Field

app = FastAPI(title="TaskFlow+ Priority Predictor")


class PredictRequest(BaseModel):
    deadline: date = Field(..., description="Deadline in YYYY-MM-DD format")
    # Optional metadata (not required by the simple rule-based logic,
    # but included to match the .NET contract for "basic metadata").
    title: str | None = Field(default=None)
    description: str | None = Field(default=None)


class PredictResponse(BaseModel):
    priority: Literal["Low", "Medium", "High"]


def predict_priority(deadline: date) -> str:
    today = date.today()
    days_until = (deadline - today).days

    # Simple scoring logic:
    # - deadline is near (<= 3 days) -> High
    # - deadline is in the next week (<= 7 days) -> Medium
    # - otherwise -> Low
    if days_until <= 3:
        return "High"
    if days_until <= 7:
        return "Medium"
    return "Low"


@app.get("/health")
def health():
    return {"status": "ok"}


@app.post("/predict", response_model=PredictResponse)
def predict(req: PredictRequest):
    return PredictResponse(priority=predict_priority(req.deadline))

