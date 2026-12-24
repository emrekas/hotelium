# PUT /booking/v1/reservation-actions/{id}/checkin
BookingReservation-actionsByIdCheckinPut | service: booking | tag: ReservationActions | kind: write
Summary: Check-in of a reservation.
Check in a specific reservation which is in status 'Confirmed', and has a unit assigned. This changes the status to 'InHouse', and sets the check-in date and time.
Auth: oauth2, any of scopes: reservations.manage, admin | fine-grained permission: core.reservations.modify

## Parameters
- id (path, string, req) - Id of the reservation that should be processed.
- withCityTax (query, boolean, opt) - Define if city tax should be added for this reservation or not. The default is "true".

## Responses
204 Check-in of the reservation was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
