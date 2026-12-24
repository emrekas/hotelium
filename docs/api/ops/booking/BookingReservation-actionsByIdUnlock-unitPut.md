# PUT /booking/v1/reservation-actions/{id}/unlock-unit
BookingReservation-actionsByIdUnlock-unitPut | service: booking | tag: ReservationActions | kind: write
Summary: Unlock unit assignment for a reservation.
Unlocks the currently assigned unit(s) for a reservation that were previously locked, allowing reassignment or unassignment operations.
The unit assignment must currently be in a locked state.
Auth: oauth2, any of scopes: reservations.manage, admin | fine-grained permission: core.reservations.modify

## Parameters
- id (path, string, req) - Id of the reservation

## Responses
204 Reservation was unlocked successfully.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
