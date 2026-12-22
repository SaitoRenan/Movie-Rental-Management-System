# Movie Rental API

A REST API for the same problem as the console project in this repository, now with a database, validation and tests.

Built with Python, FastAPI, SQLAlchemy and SQLite. Developed with the help of Claude, an AI assistant.

## Run locally

```bash
cd api
python -m venv .venv
.venv\Scripts\activate        # Linux and macOS: source .venv/bin/activate
pip install -r requirements.txt
uvicorn app.main:app --reload
```

Open http://127.0.0.1:8000/docs to try the endpoints in the browser. The data is stored in `rental.db`. Set `DATABASE_URL` to use another file.

## Endpoints

| Method | Path | Purpose |
| --- | --- | --- |
| GET, POST | `/movies` | List or add movies. Filters: `search`, `genre`, `available` |
| GET, PUT, DELETE | `/movies/{id}` | Read, update or delete a movie |
| GET, POST | `/customers` | List or add customers |
| GET, PUT, DELETE | `/customers/{id}` | Read, update or delete a customer |
| GET, POST | `/rentals` | List rentals or rent a movie. Filters: `customer_id`, `overdue` |
| POST | `/rentals/{id}/return` | Return a movie and calculate the total |

Lists accept `limit` (up to 100) and `offset`.

## Rules

- There is one copy of each movie, so it has at most one open rental. A unique index in the database enforces this.
- The agreed days are always charged in full. Each late day costs 1.5 daily rates.
- A rental keeps the price from the day it was made.
- Movies and customers with rentals cannot be deleted.

## Tests

```bash
pip install -r requirements-dev.txt
pytest
```

## Limitations

- There is no login. Do not expose this API to the internet or store real customer data in it.
- Tables are created at startup. There are no migrations.
