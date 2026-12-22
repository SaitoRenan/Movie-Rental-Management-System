from datetime import date
from decimal import Decimal
from typing import Annotated

from pydantic import BaseModel, ConfigDict, Field, StringConstraints

# The largest id SQLite can store. Without a limit, a bigger number is a server error.
RecordId = Annotated[int, Field(ge=1, le=2**63 - 1)]

EMAIL_PATTERN = r"^[^@\s]+@[^@\s]+\.[^@\s]+$"


def text_field(max_length: int):
    return Annotated[str, StringConstraints(strip_whitespace=True, min_length=1, max_length=max_length)]


class MovieInput(BaseModel):
    title: text_field(200)
    genre: text_field(60)
    director: text_field(120)
    release_year: int = Field(ge=1888, le=2100)
    duration_minutes: int = Field(gt=0, le=1000)
    daily_rate: Decimal = Field(gt=0, max_digits=8, decimal_places=2)


class MovieOutput(MovieInput):
    model_config = ConfigDict(from_attributes=True)

    id: int


class CustomerInput(BaseModel):
    name: text_field(120)
    email: Annotated[
        str,
        StringConstraints(strip_whitespace=True, to_lower=True, max_length=254, pattern=EMAIL_PATTERN),
    ]
    phone: text_field(30) | None = None


class CustomerOutput(CustomerInput):
    model_config = ConfigDict(from_attributes=True)

    id: int


class RentalInput(BaseModel):
    movie_id: RecordId
    customer_id: RecordId
    days: int = Field(ge=1, le=30)


class RentalOutput(BaseModel):
    model_config = ConfigDict(from_attributes=True)

    id: int
    movie_id: int
    customer_id: int
    rented_on: date
    due_on: date
    returned_on: date | None
    daily_rate: Decimal
    total: Decimal | None
