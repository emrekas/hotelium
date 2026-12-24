# GET /availability/v1/units
AvailabilityUnitsGet | service: availability | tag: Availability | kind: read
Summary: Get a list of all available units in a property
Get the list of available units for a specific property and time period.
Auth: oauth2, any of scopes: availability.read, admin | fine-grained permission: core.units_availability.read

## Parameters
- propertyId (query, string, req) - The property id
- unitGroupId (query, string, opt) - The unit group id
- from (query, string(date-time), req) - The from date and time
- to (query, string(date-time), req) - The to date and time
- includeOutOfService (query, boolean, opt) - Should units that are set OutOfService in the defined time period be returned as available.
- unitCondition (query, string, opt) enum: Clean|CleanToBeInspected|Dirty - The unit condition
- unitAttributeIds (query, array<string>, opt) - Return units with the specific unit attributes
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Return all available units. -> [AvailableUnitListModel](../../schemas/availability/AvailableUnitListModel.md)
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

Related: schemas: [AvailableUnitListModel](../../schemas/availability/AvailableUnitListModel.md) ; also used by: AvailableUnitListModel: [AvailabilityReservationsByIdUnitsGet](AvailabilityReservationsByIdUnitsGet.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md) ; feeds: [BookingReservation-actionsByIdAssign-unitByUnitIdPut](../booking/BookingReservation-actionsByIdAssign-unitByUnitIdPut.md), [InventoryUnit-actionsByIdArchivePut](../inventory/InventoryUnit-actionsByIdArchivePut.md), [InventoryUnitsByIdDelete](../inventory/InventoryUnitsByIdDelete.md), [InventoryUnitsByIdGet](../inventory/InventoryUnitsByIdGet.md), [InventoryUnitsByIdHead](../inventory/InventoryUnitsByIdHead.md), [InventoryUnitsByIdPatch](../inventory/InventoryUnitsByIdPatch.md), +2 more
