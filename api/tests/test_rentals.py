from datetime import date

import pytest
from conftest import movie_data


@pytest.fixture
def rental(client, movie, customer):
    data = {"movie_id": movie["id"], "customer_id": customer["id"], "days": 3}
    response = client.post("/rentals", json=data)
    assert response.status_code == 201
    return response.json()


def test_rental_starts_open(rental):
    assert (rental["rented_on"], rental["due_on"]) == ("2026-01-10", "2026-01-13")
    assert rental["returned_on"] is None
    assert rental["total"] is None


@pytest.mark.parametrize(
    ("returned_on", "total"),
    [
        (date(2026, 1, 11), "15.00"),  # Early: the agreed 3 days are still charged.
        (date(2026, 1, 13), "15.00"),
        (date(2026, 1, 15), "30.00"),  # 2 late days at 1.5 x 5.00 each.
    ],
)
def test_total_includes_the_late_fee(client, clock, rental, returned_on, total):
    clock.today = returned_on
    assert client.post(f"/rentals/{rental['id']}/return").json()["total"] == total


def test_price_change_does_not_affect_an_open_rental(client, clock, movie, rental):
    client.put(f"/movies/{movie['id']}", json=movie_data(daily_rate="50.00"))
    clock.today = date(2026, 1, 13)
    assert client.post(f"/rentals/{rental['id']}/return").json()["total"] == "15.00"


def test_movie_can_only_be_rented_again_after_its_return(client, rental):
    again = {"movie_id": rental["movie_id"], "customer_id": rental["customer_id"], "days": 1}
    assert client.get("/movies", params={"available": True}).json() == []
    assert client.post("/rentals", json=again).status_code == 409

    client.post(f"/rentals/{rental['id']}/return")
    assert len(client.get("/movies", params={"available": True}).json()) == 1
    assert client.post("/rentals", json=again).status_code == 201


def test_rental_cannot_be_returned_twice(client, rental):
    assert client.post(f"/rentals/{rental['id']}/return").status_code == 200
    assert client.post(f"/rentals/{rental['id']}/return").status_code == 409


def test_overdue_filter(client, clock, rental):
    clock.today = date(2026, 1, 13)
    assert client.get("/rentals", params={"overdue": True}).json() == []
    clock.today = date(2026, 1, 14)
    assert [item["id"] for item in client.get("/rentals", params={"overdue": True}).json()] == [rental["id"]]


def test_records_with_rentals_cannot_be_deleted(client, rental):
    assert client.delete(f"/movies/{rental['movie_id']}").status_code == 409
    assert client.delete(f"/customers/{rental['customer_id']}").status_code == 409


def test_unknown_movie_or_customer(client, movie, customer):
    assert client.post("/rentals", json={"movie_id": 99, "customer_id": customer["id"], "days": 1}).status_code == 404
    assert client.post("/rentals", json={"movie_id": movie["id"], "customer_id": 99, "days": 1}).status_code == 404


def test_id_too_large_for_the_database_is_rejected(client):
    assert client.get(f"/movies/{2**64}").status_code == 422
