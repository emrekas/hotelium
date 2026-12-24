# HEAD /inventory/v1/unit-attributes/{id}
InventoryUnit-attributesByIdHead | service: inventory | tag: UnitAttribute | kind: read
Summary: Check if a unit attribute exists
Check if a unit attribute exists
Auth: oauth2, any of scopes: unitattributes.read, setup.read, setup.manage, admin | fine-grained permission: core.unit_attributes.read

## Parameters
- id (path, string, req) - The id of the unit attribute.

## Responses
200 The unit attribute exists.

## Errors
standard: 400 401 403 404 499 500 503 (see ../../errors.md)

Related: needs: id <- [AvailabilityReservationsByIdUnitsGet](../availability/AvailabilityReservationsByIdUnitsGet.md), [InventoryUnitsByIdGet](InventoryUnitsByIdGet.md), [InventoryUnitsGet](InventoryUnitsGet.md)
