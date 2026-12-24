# DELETE /inventory/v1/unit-attributes/{id}
InventoryUnit-attributesByIdDelete | service: inventory | tag: UnitAttribute | kind: destructive
Summary: Deletes unit attribute
Deletes unit attribute
Auth: oauth2, any of scopes: unitattributes.delete, setup.manage, admin | fine-grained permission: core.unit_attributes.delete

## Parameters
- id (path, string, req) - Id of unit attribute

## Responses
204 No Content

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [AvailabilityReservationsByIdUnitsGet](../availability/AvailabilityReservationsByIdUnitsGet.md), [InventoryUnitsByIdGet](InventoryUnitsByIdGet.md), [InventoryUnitsGet](InventoryUnitsGet.md)
