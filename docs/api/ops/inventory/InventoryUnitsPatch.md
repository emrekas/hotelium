# PATCH /inventory/v1/units
InventoryUnitsPatch | service: inventory | tag: Unit | kind: write
Summary: Allows to patch one or more units
Here's a list of allowed operations:
- Set unit condition
- Set unit description
- Set unit name
- Set unit unitGroupId
- Set unit maxPersons
- Add unit attribute
- Remove unit attribute
Auth: oauth2, any of scopes: units.manage, setup.manage, admin | fine-grained permission: core.units.modify, core.units.status.condition.modify

## Parameters
- unitIds (query, array<string>, req)

## Request body (required): array<[Operation](../../schemas/inventory/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Units were successfully modified.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/inventory/Operation.md) ; also used by: Operation: [InventoryPropertiesByIdPatch](InventoryPropertiesByIdPatch.md), [InventoryUnit-attributesByIdPatch](InventoryUnit-attributesByIdPatch.md), [InventoryUnitsByIdPatch](InventoryUnitsByIdPatch.md) ; needs: unitIds <- [AvailabilityReservationsByIdUnitsGet](../availability/AvailabilityReservationsByIdUnitsGet.md), [AvailabilityUnitsGet](../availability/AvailabilityUnitsGet.md), [InventoryUnitsGet](InventoryUnitsGet.md)
