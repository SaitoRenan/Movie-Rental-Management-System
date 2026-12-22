import os
from collections.abc import Iterator

from sqlalchemy import create_engine, event
from sqlalchemy.orm import DeclarativeBase, Session, sessionmaker

DATABASE_URL = os.getenv("DATABASE_URL", "sqlite:///rental.db")

engine = create_engine(DATABASE_URL)
SessionLocal = sessionmaker(bind=engine)


class Base(DeclarativeBase):
    pass


def enable_foreign_keys(connection, _record) -> None:
    """SQLite ignores foreign keys unless each connection turns them on."""
    connection.execute("PRAGMA foreign_keys = ON")


if engine.dialect.name == "sqlite":
    event.listen(engine, "connect", enable_foreign_keys)


def get_session() -> Iterator[Session]:
    with SessionLocal() as session:
        yield session
