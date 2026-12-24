# PUT /booking/v1/reservation-actions/{id}/cancel
BookingReservation-actionsByIdCancelPut | service: booking | tag: ReservationActions | kind: destructive
Summary: Cancel a reservation.
Cancel a specific reservation which is in status 'Confirmed' and where the arrival time is in the future.
This changes the status to 'Canceled', and sets the cancellation date and time.
Auth: oauth2, any of scopes: reservations.manage, admin | fine-grained permission: core.reservations.cancel

## Parameters
- id (path, string, req) - Id of the reservation that should be processed.

## Responses
204 Cancellation of the reservation was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
