# GET /availability/v1/properties/{id}
AvailabilityPropertiesByIdGet | service: availability | tag: Availability | kind: read
Summary: Get house-level overbooking for a given property.
Auth: oauth2, any of scopes: availability.read, admin | fine-grained permission: core.properties_availability.read

## Parameters
- id (path, string, req) - The ID of the property.
- from (query, string(date), req) - The first day of the time period from which availability will be modified.
- to (query, string(date), req) - The last day of the time period until which availability will be modified.
- timeSliceTemplate (query, string, req) enum: DayUse|OverNight [default "OverNight"] - The time slice template.
- unitGroupType (query, string, req) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other [default "BedRoom"] - The unit group type.

## Responses
200 OK -> [HouseOverbookingListModel](../../schemas/availability/HouseOverbookingListModel.md)
- timeSlices (array<[HouseOverbookingTimeSliceModel](../../schemas/availability/HouseOverbookingTimeSliceModel.md)>, req) - A list of time slices where house-level overbooking is applied
  - from (string(date-time), req) - The time the slice starts.
  - to (string(date-time), req) - The time the slice ends.
  - houseOverbookingLimit (integer(int32), req) - The overbooking limit applied.
- count (integer(int64), req) - Total count of items
204 No Content

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [HouseOverbookingListModel](../../schemas/availability/HouseOverbookingListModel.md) ; needs: id <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
