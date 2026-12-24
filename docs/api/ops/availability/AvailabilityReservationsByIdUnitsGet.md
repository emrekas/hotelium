# GET /availability/v1/reservations/{id}/units
AvailabilityReservationsByIdUnitsGet | service: availability | tag: ReservationAvailability | kind: read
Summary: Get a list of all available units for a reservation
Get the list of available units for a specific reservation and time period.
Auth: oauth2, any of scopes: availability.read, reservations.manage, admin | fine-grained permission: core.reservations_availability.read

## Parameters
- id (path, string, req) - The id of the reservation
- unitGroupId (query, string, opt) - The unit group id
- from (query, string(date-time), opt) - The from date and time
- to (query, string(date-time), opt) - The to date and time
- includeOutOfService (query, boolean, opt) - Should units that are set OutOfService in the defined time period be returned as available.
- unitCondition (query, string, opt) enum: Clean|CleanToBeInspected|Dirty - The unit condition
- unitAttributeIds (query, array<string>, opt) - Return units with the specific unit attributes
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Return all available units for the reservation. -> [AvailableUnitListModel](../../schemas/availability/AvailableUnitListModel.md)
- units (array<[AvailableUnitItemModel](../../schemas/availability/AvailableUnitItemModel.md)>, req) - List of units
  - id (string, req) - The unit id
  - name (string, req) [len 1..] - The name for the unit
  - description (string, req) [len 1..] - The description for the unit
  - property ([EmbeddedPropertyModel](../../schemas/availability/EmbeddedPropertyModel.md), req)
  - unitGroup ([EmbeddedUnitGroupModel](../../schemas/availability/EmbeddedUnitGroupModel.md))
  - status ([AvailableUnitItemStatusModel](../../schemas/availability/AvailableUnitItemStatusModel.md), req)
  - maxPersons (integer(int32), req) - Maximum number of persons for the unit
  - attributes (array<[UnitAttributeModel](../../schemas/availability/UnitAttributeModel.md)>, null) - Collection of user defined attributes of unit
- count (integer(int64), req) - Total count of items
204 There are no available units matching your criteria.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [AvailableUnitListModel](../../schemas/availability/AvailableUnitListModel.md) ; also used by: AvailableUnitListModel: [AvailabilityUnitsGet](AvailabilityUnitsGet.md) ; needs: id <- [BookingBookingsByIdReservationsPost](../booking/BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](../booking/BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](../booking/BookingReservationsGet.md) ; feeds: [BookingReservation-actionsByIdAssign-unitByUnitIdPut](../booking/BookingReservation-actionsByIdAssign-unitByUnitIdPut.md), [InventoryUnit-actionsByIdArchivePut](../inventory/InventoryUnit-actionsByIdArchivePut.md), [InventoryUnit-attributesByIdDelete](../inventory/InventoryUnit-attributesByIdDelete.md), [InventoryUnit-attributesByIdGet](../inventory/InventoryUnit-attributesByIdGet.md), [InventoryUnit-attributesByIdHead](../inventory/InventoryUnit-attributesByIdHead.md), [InventoryUnit-attributesByIdPatch](../inventory/InventoryUnit-attributesByIdPatch.md), +6 more
