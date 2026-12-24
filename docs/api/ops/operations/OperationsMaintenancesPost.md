# POST /operations/v1/maintenances
OperationsMaintenancesPost | service: operations | tag: Maintenance | kind: write
Summary: Create a new maintenance window
Use this call to create a new maintenance window for the given unit. You can only create maintenances for today and days in the future.
Auth: oauth2, any of scopes: maintenances.create, maintenances.manage, admin | fine-grained permission: core.maintenances.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateMaintenanceModel](../../schemas/operations/CreateMaintenanceModel.md)
- unitId (string, req) - The id of the unit
- from (string(date-time), req) - Date and time the maintenance begins. Has to be today or on a day in the future
- to (string(date-time), req) - Date and time the maintenance ends. Has to be later than from
- type (string, req) enum: OutOfService|OutOfOrder|OutOfInventory - The type of maintenance that is planned for the unit. A small repair (OutOfService), a bigger disfunction that does not allow to sell the unit (OutOfOrder) or is it under construction (OutOfInventory)
- description (string, null) - Description of the maintenance

## Responses
201 Creation of the new maintenance was successful. -> [MaintenanceCreatedModel](../../schemas/operations/MaintenanceCreatedModel.md) [headers: Location]
- id (string, req) - The id for the scheduled maintenance

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateMaintenanceModel](../../schemas/operations/CreateMaintenanceModel.md), [MaintenanceCreatedModel](../../schemas/operations/MaintenanceCreatedModel.md) ; needs: body.unitId <- [AvailabilityReservationsByIdUnitsGet](../availability/AvailabilityReservationsByIdUnitsGet.md), [AvailabilityUnitsGet](../availability/AvailabilityUnitsGet.md), [InventoryUnitsGet](../inventory/InventoryUnitsGet.md) ; feeds: [OperationsMaintenancesByIdDelete](OperationsMaintenancesByIdDelete.md), [OperationsMaintenancesByIdGet](OperationsMaintenancesByIdGet.md), [OperationsMaintenancesByIdHead](OperationsMaintenancesByIdHead.md), [OperationsMaintenancesByIdPatch](OperationsMaintenancesByIdPatch.md)
