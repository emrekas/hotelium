# PATCH /availability/v1/properties/{id}
AvailabilityPropertiesByIdPatch | service: availability | tag: Availability | kind: write
Summary: Allows to modify availability of a given property.
You can replace HouseOverbookingLimit on the property-level.
Auth: oauth2, any of scopes: availability.manage, admin | fine-grained permission: core.properties_availability.modify

## Parameters
- id (path, string, req) - The ID of the property to be updated.
- from (query, string(date), req) - The first day of the time period from which availability will be modified.
- to (query, string(date), req) - The last day of the time period until which availability will be modified.
- timeSliceTemplate (query, string, req) enum: DayUse|OverNight [default "OverNight"] - The time slice template.
- unitGroupType (query, string, req) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other [default "BedRoom"] - The unit group type.

## Request body (required): array<[Operation](../../schemas/availability/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 No Content

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/availability/Operation.md) ; also used by: Operation: [AvailabilityUnit-groupsByIdPatch](AvailabilityUnit-groupsByIdPatch.md) ; needs: id <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
