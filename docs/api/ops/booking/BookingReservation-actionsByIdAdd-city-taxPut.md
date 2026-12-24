# PUT /booking/v1/reservation-actions/{id}/add-city-tax
BookingReservation-actionsByIdAdd-city-taxPut | service: booking | tag: ReservationActions | kind: write
Summary: Adds the city tax to a reservation.
Use this if you want to add the city tax to a reservation.
Auth: oauth2, any of scopes: reservations.manage, admin | fine-grained permission: core.reservations.modify

## Parameters
- id (path, string, req) - Id of the reservation.

## Responses
204 Addition of the city tax for the reservation was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
