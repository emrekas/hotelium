# PUT /booking/v1/reservation-actions/{id}/noshow
BookingReservation-actionsByIdNoshowPut | service: booking | tag: ReservationActions | kind: write
Summary: Set a reservation to No-show.
Set a specific reservation to No-show which is in status 'Confirmed' and where the arrival date is in the past.
This changes the status to 'NoShow', and sets the no-show date and time.
Auth: oauth2, any of scopes: reservations.manage, admin | fine-grained permission: core.reservations.noshow

## Parameters
- id (path, string, req) - Id of the reservation that should be processed.

## Responses
204 Setting the reservation to No-show was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
