# PUT /booking/v1/reservation-actions/{id}/assign-unit/{unitId}
BookingReservation-actionsByIdAssign-unitByUnitIdPut | service: booking | tag: ReservationActions | kind: write
Summary: Assign a specific unit to a reservation.
Assigns a specific unit to a reservation which is in state 'Confirmed' or 'InHouse'.
If the unit is not available, the call will return an error, and no unit will be assigned.
Auth: oauth2, any of scopes: reservations.assign-unit, reservations.manage, admin | fine-grained permission: core.reservations.modify

## Parameters
- id (path, string, req) - Id of the reservation the unit should be assigned to.
- unitId (path, string, req) - The id of the unit to be assigned.
- from (query, string, opt) - The start date and optional time for the unit assignment. If not specified, the reservation's arrival will be used.
- to (query, string, opt) - The end date and optional time for the unit assignment. If not specified, the reservation's departure will be used.
- lockUnit (query, boolean, opt) - Whether to lock the unit for the duration of the reservation. If not specified, the unit will not be locked.

## Responses
200 Unit assignment was successful. -> [AssignedUnitModel](../../schemas/booking/AssignedUnitModel.md)
- unit ([EmbeddedUnitModel](../../schemas/booking/EmbeddedUnitModel.md), req)
  - id (string, req) - The unit id
  - name (string, null) - The name for the unit
  - description (string, null) - The description for the unit
  - unitGroupId (string, null) - The unit group id

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [AssignedUnitModel](../../schemas/booking/AssignedUnitModel.md) ; needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md); unitId <- [AvailabilityReservationsByIdUnitsGet](../availability/AvailabilityReservationsByIdUnitsGet.md), [AvailabilityUnitsGet](../availability/AvailabilityUnitsGet.md), [InventoryUnitsGet](../inventory/InventoryUnitsGet.md)
