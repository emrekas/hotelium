# PATCH /availability/v1/unit-groups/{id}
AvailabilityUnit-groupsByIdPatch | service: availability | tag: Availability | kind: write
Summary: Allows to modify the unit group availability
You can replace AllowedOverbooking for a unit group
Auth: oauth2, any of scopes: availability.manage, admin | fine-grained permission: core.unit_groups_availability.modify

## Parameters
- id (path, string, req) - Id of the unit group to be modified.
- from (query, string(date), req) - First day of the time period from which availability will be modified
- to (query, string(date), req) - Last day of the time period until which availability will be modified
- timeSliceTemplate (query, string, req) enum: DayUse|OverNight - The time slice template

## Request body (required): array<[Operation](../../schemas/availability/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/availability/Operation.md) ; also used by: Operation: [AvailabilityPropertiesByIdPatch](AvailabilityPropertiesByIdPatch.md) ; needs: id <- [InventoryUnit-groupsGet](../inventory/InventoryUnit-groupsGet.md), [InventoryUnit-groupsPost](../inventory/InventoryUnit-groupsPost.md)
