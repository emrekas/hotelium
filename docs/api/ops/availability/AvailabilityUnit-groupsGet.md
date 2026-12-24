# GET /availability/v1/unit-groups
AvailabilityUnit-groupsGet | service: availability | tag: Availability | kind: read
Summary: Get a list of all available unit groups in a property
Get the list of available unit groups for a specific property and time period.
Auth: oauth2, any of scopes: availability.read, admin | fine-grained permission: core.unit_groups_availability.read

## Parameters
- propertyId (query, string, req) - The property id
- from (query, string(date), req) - First day of the requested time period. The given day will be included in the response.
- to (query, string(date), req) - Last day of the requested time period. The given day will be included in the response.
- timeSliceTemplate (query, string, opt) enum: DayUse|OverNight - The time slice template, defaults to 'over night'
- unitGroupTypes (query, array<string>, opt) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - Filter result by requested unit group types
- timeSliceDefinitionIds (query, array<string>, opt) - The time slice definition ids
- unitGroupIds (query, array<string>, opt) - The unit group ids
- adults (query, integer(int32), opt) - The number of adults you want availability for, defaults to 1
- childrenAges (query, array<integer(int32)>, opt) - The ages of the children you want availability for
- onlySellable (query, boolean, opt) - When set to 'true', only the unit groups sold by the specified time slice template and time slice definition ids are returned, otherwise all unit groups are returned
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Return all available unit groups. -> [AvailableUnitGroupListModel](../../schemas/availability/AvailableUnitGroupListModel.md)
- timeSlices (array<[UnitGroupAvailabilityTimeSliceItemModel](../../schemas/availability/UnitGroupAvailabilityTimeSliceItemModel.md)>, req) - List of time slices
  - from (string(date-time), req) - Date and time the time slice begins
  - to (string(date-time), req) - Date and time the time slice ends
  - property ([PropertyAvailabilityModel](../../schemas/availability/PropertyAvailabilityModel.md), req)
  - unitGroups (array<[UnitGroupAvailabilityItemModel](../../schemas/availability/UnitGroupAvailabilityItemModel.md)>, req) - List of unit group availabilities for this time slice
- count (integer(int64), req) - Total count of items
204 There are no available unit groups matching your criteria.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [AvailableUnitGroupListModel](../../schemas/availability/AvailableUnitGroupListModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
