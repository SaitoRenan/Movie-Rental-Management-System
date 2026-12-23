"""Operations that movies and customers share."""

from typing import TypeVar

from fastapi import HTTPException
from pydantic import BaseModel
from sqlalchemy.exc import IntegrityError
from sqlalchemy.orm import Session

from app.database import Base

Record = TypeVar("Record", bound=Base)


def get_or_404(session: Session, model: type[Record], record_id: int) -> Record:
    record = session.get(model, record_id)
    if record is None:
        raise HTTPException(status_code=404, detail=f"{model.__name__} not found.")
    return record


def commit_or_409(session: Session, detail: str) -> None:
    """Turn a broken database rule into a clear "conflict" answer."""
    try:
        session.commit()
    except IntegrityError as error:
        session.rollback()
        raise HTTPException(status_code=409, detail=detail) from error


def save(session: Session, record: Record, data: BaseModel, conflict: str) -> Record:
    for field, value in data.model_dump().items():
        setattr(record, field, value)
    session.add(record)
    commit_or_409(session, conflict)
    return record


def delete(session: Session, model: type[Base], record_id: int) -> None:
    session.delete(get_or_404(session, model, record_id))
    commit_or_409(session, f"{model.__name__} has rentals and cannot be deleted.")
