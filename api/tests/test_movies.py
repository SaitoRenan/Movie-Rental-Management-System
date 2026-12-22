import pytest
from conftest import movie_data


def test_create_read_update_and_delete(client, movie):
    url = f"/movies/{movie['id']}"
    assert client.get(url).json() == movie

    updated = client.put(url, json=movie_data(daily_rate="7.50"))
    assert updated.status_code == 200
    assert client.get(url).json()["daily_rate"] == "7.50"

    assert client.delete(url).status_code == 204
    assert client.get(url).status_code == 404


@pytest.mark.parametrize(
    "invalid",
    [{"title": "   "}, {"release_year": 1700}, {"duration_minutes": 0}, {"daily_rate": "-1"}, {"daily_rate": "1.999"}],
)
def test_invalid_movie_is_rejected(client, invalid):
    assert client.post("/movies", json=movie_data(**invalid)).status_code == 422


def test_search_genre_and_pages(client):
    for title, genre in [("City of God", "Crime"), ("Bacurau", "Thriller"), ("100% Wolf", "Animation")]:
        client.post("/movies", json=movie_data(title=title, genre=genre))

    def titles(**params):
        return [movie["title"] for movie in client.get("/movies", params=params).json()]

    assert titles(search="city") == ["City of God"]
    assert titles(search="%") == ["100% Wolf"]
    assert titles(genre="thriller") == ["Bacurau"]
    assert titles(limit=1, offset=1) == ["Bacurau"]
    assert client.get("/movies", params={"limit": 101}).status_code == 422
