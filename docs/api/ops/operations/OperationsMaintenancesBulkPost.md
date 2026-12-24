# POST /operations/v1/maintenances/bulk
OperationsMaintenancesBulkPost | service: operations | tag: Maintenance | kind: write
Summary: Create multiple maintenances
Use this call to create multiple maintenances.
Auth: oauth2, any of scopes: maintenances.create, setup.manage, admin | fine-grained permission: core.maintenances.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [BulkCreateMaintenancesModel](../../schemas/operations/BulkCreateMaintenancesModel.md)
- maintenances (array<[CreateMaintenanceModel](../../schemas/operations/CreateMaintenanceModel.md)>, req) - The list of maintenances
  - unitId (string, req) - The id of the unit
  - from (string(date-time), req) - Date and time the maintenance begins. Has to be today or on a day in the future
  - to (string(date-time), req) - Date and time the maintenance ends. Has to be later than from
  - type (string, req) enum: OutOfService|OutOfOrder|OutOfInventory - The type of maintenance that is planned for the unit. A small repair (OutOfService), a bigger disfunction that does not allow to sell the unit (OutOfOrder) or is it under construction (OutOfInventory)
  - description (string, null) - Description of the maintenance

## Responses
200 Success. -> [BulkMaintenancesCreatedModel](../../schemas/operations/BulkMaintenancesCreatedModel.md)
- ids (array<string>, req) - The maintenance ids

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [BulkCreateMaintenancesModel](../../schemas/operations/BulkCreateMaintenancesModel.md), [BulkMaintenancesCreatedModel](../../schemas/operations/BulkMaintenancesCreatedModel.md)
