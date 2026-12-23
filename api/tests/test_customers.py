def test_create_read_update_and_delete(client, customer):
    url = f"/customers/{customer['id']}"
    assert client.get(url).json()["name"] == "Ana Lima"

    client.put(url, json={"name": "Ana Souza", "email": "ana@example.com"})
    assert client.get("/customers").json()[0]["name"] == "Ana Souza"

    assert client.delete(url).status_code == 204
    assert client.get(url).status_code == 404


def test_email_must_be_valid_and_unique(client, customer):
    assert client.post("/customers", json={"name": "Bia", "email": "not-an-email"}).status_code == 422

    repeated = client.post("/customers", json={"name": "Bia", "email": "ANA@example.com"})
    assert repeated.status_code == 409
    assert repeated.json()["detail"] == "This email is already registered."
