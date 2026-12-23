from contextlib import asynccontextmanager
from datetime import date, timedelta
from typing import Annotated

from fastapi import Depends, FastAPI, HTTPException, Query
from sqlalchemy import select
from sqlalchemy.orm import Session

from app import crud
from app.database import Base, engine, get_session
from app.models import Customer, Movie, Rental
from app.pricing import rental_total
from app.schemas import (
    CustomerInput,
    CustomerOutput,
    MovieInput,
    MovieOutput,
    RecordId,
    RentalInput,
    RentalOutput,
)

EMAIL_IN_USE = "This email is already registered."


@asynccontextmanager
async def lifespan(_app: FastAPI):
    Base.metadata.create_all(engine)
    yield


app = FastAPI(title="Movie Rental API", version="1.0.0", lifespan=lifespan)


def get_today() -> date:
    """A dependency, so the tests can choose the current date."""
    return date.today()


SessionDep = Annotated[Session, Depends(get_session)]
TodayDep = Annotated[date, Depends(get_today)]
Limit = Annotated[int, Query(ge=1, le=100)]
Offset = Annotated[int, Query(ge=0, le=1_000_000)]


@app.get("/movies", response_model=list[MovieOutput], tags=["movies"])
def list_movies(
    session: SessionDep,
    search: str | None = None,
    genre: str | None = None,
    available: bool | None = None,
    limit: Limit = 20,
    offset: Offset = 0,
):
    query = select(Movie).order_by(Movie.id).limit(limit).offset(offset)
    if search:
        query = query.where(Movie.title.icontains(search, autoescape=True))
    if genre:
        query = query.where(Movie.genre.ilike(genre))
    if available is not None:
        rented = select(Rental.id).where(Rental.movie_id == Movie.id, Rental.returned_on.is_(None)).exists()
        query = query.where(~rented if available else rented)
    return session.scalars(query).all()


@app.post("/movies", response_model=MovieOutput, status_code=201, tags=["movies"])
def create_movie(data: MovieInput, session: SessionDep):
    return crud.save(session, Movie(), data, "The movie could not be saved.")


@app.get("/movies/{movie_id}", response_model=MovieOutput, tags=["movies"])
def read_movie(movie_id: RecordId, session: SessionDep):
    return crud.get_or_404(session, Movie, movie_id)


@app.put("/movies/{movie_id}", response_model=MovieOutput, tags=["movies"])
def update_movie(movie_id: RecordId, data: MovieInput, session: SessionDep):
    movie = crud.get_or_404(session, Movie, movie_id)
    return crud.save(session, movie, data, "The movie could not be saved.")


@app.delete("/movies/{movie_id}", status_code=204, tags=["movies"])
def delete_movie(movie_id: RecordId, session: SessionDep):
    crud.delete(session, Movie, movie_id)


@app.get("/customers", response_model=list[CustomerOutput], tags=["customers"])
def list_customers(session: SessionDep, limit: Limit = 20, offset: Offset = 0):
    return session.scalars(select(Customer).order_by(Customer.id).limit(limit).offset(offset)).all()


@app.post("/customers", response_model=CustomerOutput, status_code=201, tags=["customers"])
def create_customer(data: CustomerInput, session: SessionDep):
    return crud.save(session, Customer(), data, EMAIL_IN_USE)


@app.get("/customers/{customer_id}", response_model=CustomerOutput, tags=["customers"])
def read_customer(customer_id: RecordId, session: SessionDep):
    return crud.get_or_404(session, Customer, customer_id)


@app.put("/customers/{customer_id}", response_model=CustomerOutput, tags=["customers"])
def update_customer(customer_id: RecordId, data: CustomerInput, session: SessionDep):
    customer = crud.get_or_404(session, Customer, customer_id)
    return crud.save(session, customer, data, EMAIL_IN_USE)


@app.delete("/customers/{customer_id}", status_code=204, tags=["customers"])
def delete_customer(customer_id: RecordId, session: SessionDep):
    crud.delete(session, Customer, customer_id)


@app.get("/rentals", response_model=list[RentalOutput], tags=["rentals"])
def list_rentals(
    session: SessionDep,
    today: TodayDep,
    customer_id: RecordId | None = None,
    overdue: bool = False,
    limit: Limit = 20,
    offset: Offset = 0,
):
    query = select(Rental).order_by(Rental.id).limit(limit).offset(offset)
    if customer_id is not None:
        query = query.where(Rental.customer_id == customer_id)
    if overdue:
        query = query.where(Rental.returned_on.is_(None), Rental.due_on < today)
    return session.scalars(query).all()


@app.post("/rentals", response_model=RentalOutput, status_code=201, tags=["rentals"])
def rent_movie(data: RentalInput, session: SessionDep, today: TodayDep):
    movie = crud.get_or_404(session, Movie, data.movie_id)
    customer = crud.get_or_404(session, Customer, data.customer_id)
    rental = Rental(
        movie=movie,
        customer=customer,
        rented_on=today,
        due_on=today + timedelta(days=data.days),
        daily_rate=movie.daily_rate,
    )
    session.add(rental)
    crud.commit_or_409(session, "This movie is already rented.")
    return rental


@app.post("/rentals/{rental_id}/return", response_model=RentalOutput, tags=["rentals"])
def return_movie(rental_id: RecordId, session: SessionDep, today: TodayDep):
    rental = crud.get_or_404(session, Rental, rental_id)
    if rental.returned_on is not None:
        raise HTTPException(status_code=409, detail="This rental was already returned.")
    rental.returned_on = today
    rental.total = rental_total(rental.daily_rate, rental.rented_on, rental.due_on, today)
    session.commit()
    return rental
