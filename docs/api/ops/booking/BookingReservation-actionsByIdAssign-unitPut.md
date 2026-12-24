# PUT /booking/v1/reservation-actions/{id}/assign-unit
BookingReservation-actionsByIdAssign-unitPut | service: booking | tag: ReservationActions | kind: write
Summary: Assign a unit to a reservation.
Assigns one of the available units to a reservation which is in state 'Confirmed' or 'InHouse'.
Auth: oauth2, any of scopes: reservations.assign-unit, reservations.manage, admin | fine-grained permission: core.reservations.modify

## Parameters
- id (path, string, req) - Id of the reservation a unit should be assigned to.
- unitConditions (query, array<string>, opt) enum: Clean|CleanToBeInspected|Dirty - The optional unit conditions for unit that you want to auto assign for.

## Responses
200 Unit assignment was successful. -> [AutoAssignedUnitListModel](../../schemas/booking/AutoAssignedUnitListModel.md)
- timeSlices (array<[AutoAssignedUnitItemModel](../../schemas/booking/AutoAssignedUnitItemModel.md)>, req) - The list of time slices with the respective assigned unit
  - unit ([EmbeddedUnitModel](../../schemas/booking/EmbeddedUnitModel.md), req)
  - from (string(date-time), req) - The start date and time for this time slice
  - to (string(date-time), req) - The end date and time for this time slice

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [AutoAssignedUnitListModel](../../schemas/booking/AutoAssignedUnitListModel.md) ; needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
