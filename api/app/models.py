from datetime import date
from decimal import Decimal

from sqlalchemy import CheckConstraint, ForeignKey, Index, Numeric, String, text
from sqlalchemy.orm import Mapped, mapped_column, relationship

from app.database import Base


class Movie(Base):
    __tablename__ = "movies"

    id: Mapped[int] = mapped_column(primary_key=True)
    title: Mapped[str] = mapped_column(String(200), index=True)
    genre: Mapped[str] = mapped_column(String(60), index=True)
    director: Mapped[str] = mapped_column(String(120))
    release_year: Mapped[int]
    duration_minutes: Mapped[int]
    daily_rate: Mapped[Decimal] = mapped_column(Numeric(8, 2))


class Customer(Base):
    __tablename__ = "customers"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str] = mapped_column(String(120), index=True)
    email: Mapped[str] = mapped_column(String(254), unique=True)
    phone: Mapped[str | None] = mapped_column(String(30))


class Rental(Base):
    __tablename__ = "rentals"
    __table_args__ = (
        CheckConstraint("due_on > rented_on", name="due_after_rented"),
        # The database itself refuses a second open rental of the same movie,
        # even if two requests arrive at the same moment.
        Index(
            "one_open_rental_per_movie",
            "movie_id",
            unique=True,
            sqlite_where=text("returned_on IS NULL"),
            postgresql_where=text("returned_on IS NULL"),
        ),
    )

    id: Mapped[int] = mapped_column(primary_key=True)
    movie_id: Mapped[int] = mapped_column(ForeignKey("movies.id"))
    customer_id: Mapped[int] = mapped_column(ForeignKey("customers.id"), index=True)
    rented_on: Mapped[date]
    due_on: Mapped[date]
    returned_on: Mapped[date | None]
    # Copied from the movie, so a later price change does not alter old rentals.
    daily_rate: Mapped[Decimal] = mapped_column(Numeric(8, 2))
    total: Mapped[Decimal | None] = mapped_column(Numeric(10, 2))

    movie: Mapped[Movie] = relationship()
    customer: Mapped[Customer] = relationship()
