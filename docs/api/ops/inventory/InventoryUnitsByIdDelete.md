# DELETE /inventory/v1/units/{id}
InventoryUnitsByIdDelete | service: inventory | tag: Unit | kind: destructive
Summary: Delete a unit
Use this call to delete a unit.
Auth: oauth2, any of scopes: units.delete, setup.manage, admin | fine-grained permission: core.units.delete

## Parameters
- id (path, string, req) - The id of the unit.

## Responses
204 Deletion of the unit was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [AvailabilityReservationsByIdUnitsGet](../availability/AvailabilityReservationsByIdUnitsGet.md), [AvailabilityUnitsGet](../availability/AvailabilityUnitsGet.md), [InventoryUnitsGet](InventoryUnitsGet.md)
