# PUT /booking/v1/reservation-actions/{id}/lock-unit
BookingReservation-actionsByIdLock-unitPut | service: booking | tag: ReservationActions | kind: write
Summary: Lock unit assignment for a reservation.
Locks the currently assigned unit(s) for a reservation, preventing any reassignment or unassignment operations.
Only reservations in 'Confirmed' or 'InHouse' status can be locked.
At least one unit must be assigned to the reservation before locking.
Auth: oauth2, any of scopes: reservations.manage, admin | fine-grained permission: core.reservations.modify

## Parameters
- id (path, string, req) - Id of the reservation

## Responses
204 Reservation was locked successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
