# HEAD /inventory/v1/units/{id}
InventoryUnitsByIdHead | service: inventory | tag: Unit | kind: read
Summary: Check if a unit exists
Check if a unit exists by id.
Auth: oauth2, any of scopes: units.read, setup.read, setup.manage, admin | fine-grained permission: core.units.read

## Parameters
- id (path, string, req) - The id of the unit.

## Responses
200 The unit exists.

## Errors
standard: 400 401 403 404 499 500 503 (see ../../errors.md)

Related: needs: id <- [AvailabilityReservationsByIdUnitsGet](../availability/AvailabilityReservationsByIdUnitsGet.md), [AvailabilityUnitsGet](../availability/AvailabilityUnitsGet.md), [InventoryUnitsGet](InventoryUnitsGet.md)
