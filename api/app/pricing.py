from datetime import date
from decimal import Decimal

LATE_FEE_MULTIPLIER = Decimal("1.5")


def rental_total(daily_rate: Decimal, rented_on: date, due_on: date, returned_on: date) -> Decimal:
    """Charge the agreed days in full, plus 1.5 daily rates for each late day."""
    agreed_days = (due_on - rented_on).days
    late_days = max((returned_on - due_on).days, 0)
    total = daily_rate * agreed_days + daily_rate * LATE_FEE_MULTIPLIER * late_days
    return total.quantize(Decimal("0.01"))
