# PUT /booking/v1/reservation-actions/{id}/unassign-units
BookingReservation-actionsByIdUnassign-unitsPut | service: booking | tag: ReservationActions | kind: write
Summary: Unassign units from a reservation.
Unassigns units for all time slices of the given reservation. If no units are assigned for the
reservation nothing will happen. It will fail for reservations in status 'CheckedOut'.
Auth: oauth2, any of scopes: reservations.assign-unit, reservations.manage, admin | fine-grained permission: core.reservations.modify

## Parameters
- id (path, string, req) - Id of the reservation the unit should be unassigned for.

## Responses
204 Unassigning the unit was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
