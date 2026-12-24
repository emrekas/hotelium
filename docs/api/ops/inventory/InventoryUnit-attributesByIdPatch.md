# PATCH /inventory/v1/unit-attributes/{id}
InventoryUnit-attributesByIdPatch | service: inventory | tag: UnitAttribute | kind: write
Summary: Allows to modify unit attribute
Here's a list of allowed operations:
- Replace / Remove Description
Auth: oauth2, any of scopes: unitattributes.manage, setup.manage, admin | fine-grained permission: core.unit_attributes.modify

## Parameters
- id (path, string, req) - Id of unit attribute

## Request body (required): array<[Operation](../../schemas/inventory/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 No Content

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/inventory/Operation.md) ; also used by: Operation: [InventoryPropertiesByIdPatch](InventoryPropertiesByIdPatch.md), [InventoryUnitsByIdPatch](InventoryUnitsByIdPatch.md), [InventoryUnitsPatch](InventoryUnitsPatch.md) ; needs: id <- [AvailabilityReservationsByIdUnitsGet](../availability/AvailabilityReservationsByIdUnitsGet.md), [InventoryUnitsByIdGet](InventoryUnitsByIdGet.md), [InventoryUnitsGet](InventoryUnitsGet.md)
