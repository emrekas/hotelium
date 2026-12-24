# PUT /inventory/v1/unit-actions/{id}/archive
InventoryUnit-actionsByIdArchivePut | service: inventory | tag: UnitActions | kind: destructive
Summary: Archive a unit
Archive the specific unit.
This action makes unit unavailable for all operations and cannot be undone.
Auth: oauth2, any of scopes: setup.manage, admin | fine-grained permission: core.units.archive

## Parameters
- id (path, string, req) - Id of the unit that should be archived.

## Responses
204 Confirmation of the operation was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [AvailabilityReservationsByIdUnitsGet](../availability/AvailabilityReservationsByIdUnitsGet.md), [AvailabilityUnitsGet](../availability/AvailabilityUnitsGet.md), [InventoryUnitsGet](InventoryUnitsGet.md)
