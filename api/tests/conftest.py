from datetime import date

import pytest
from fastapi.testclient import TestClient
from sqlalchemy import create_engine, event
from sqlalchemy.orm import Session
from sqlalchemy.pool import StaticPool

from app.database import Base, enable_foreign_keys, get_session
from app.main import app, get_today


class Clock:
    today = date(2026, 1, 10)


@pytest.fixture
def clock():
    return Clock()


@pytest.fixture
def client(clock):
    engine = create_engine("sqlite://", connect_args={"check_same_thread": False}, poolclass=StaticPool)
    event.listen(engine, "connect", enable_foreign_keys)
    Base.metadata.create_all(engine)

    def session_for_test():
        with Session(engine) as session:
            yield session

    app.dependency_overrides[get_session] = session_for_test
    app.dependency_overrides[get_today] = lambda: clock.today
    # Not used as a context manager: startup would create the real database file.
    yield TestClient(app)
    app.dependency_overrides.clear()
    engine.dispose()


@pytest.fixture
def movie(client):
    return client.post("/movies", json=movie_data()).json()


@pytest.fixture
def customer(client):
    return client.post("/customers", json={"name": "Ana Lima", "email": "ana@example.com"}).json()


def movie_data(**changes):
    return {
        "title": "Central Station",
        "genre": "Drama",
        "director": "Walter Salles",
        "release_year": 1998,
        "duration_minutes": 110,
        "daily_rate": "5.00",
        **changes,
    }
