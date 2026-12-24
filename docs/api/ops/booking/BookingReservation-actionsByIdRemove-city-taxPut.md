# PUT /booking/v1/reservation-actions/{id}/remove-city-tax
BookingReservation-actionsByIdRemove-city-taxPut | service: booking | tag: ReservationActions | kind: write
Summary: Removes the city tax from a reservation.
Use this is you want to remove the city tax from a reservation before the stay.
Auth: oauth2, any of scopes: reservations.manage, admin | fine-grained permission: core.reservations.modify

## Parameters
- id (path, string, req) - Id of the reservation.

## Responses
204 Removal of the city tax for the reservation was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
