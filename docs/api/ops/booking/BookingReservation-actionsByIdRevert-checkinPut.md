# PUT /booking/v1/reservation-actions/{id}/revert-checkin
BookingReservation-actionsByIdRevert-checkinPut | service: booking | tag: ReservationActions | kind: write
Summary: Reverses the check-in of a reservation.
Auth: oauth2, any of scopes: reservations.manage, admin | fine-grained permission: core.reservations.modify

## Parameters
- id (path, string, req) - The ID of the reservation to reverse the check-in for.

## Responses
204 No Content

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
