# GET /operations/v1/maintenances/{id}
OperationsMaintenancesByIdGet | service: operations | tag: Maintenance | kind: read
Summary: Get a specific maintenance
Get a specific maintenance by ID.
Auth: oauth2, any of scopes: maintenances.read, maintenances.manage, admin | fine-grained permission: core.maintenances.read

## Parameters
- id (path, string, req) - The ID of the maintenance.
- expand (query, array<string>, opt) enum: unit - List of all embedded resources that should be expanded in the response. Possible values are: unit. All other values will be silently ignored.

## Responses
200 Return all the data for the maintenance. -> [MaintenanceModel](../../schemas/operations/MaintenanceModel.md)
- id (string, req) - The id for the scheduled maintenance
- unit ([EmbeddedUnitModel](../../schemas/operations/EmbeddedUnitModel.md), req)
  - id (string, req) - The unit id
  - name (string, null) - The name for the unit
  - description (string, null) - The description for the unit
  - unitGroupId (string, null) - The unit group id
- from (string(date-time), req) - Date and time the scheduled maintenance window starts
- to (string(date-time), req) - Date and time the scheduled maintenance window ends
- type (string, req) enum: OutOfService|OutOfOrder|OutOfInventory - The type of maintenance that is planned for the unit. A small repair (OutOfService), a bigger disfunction that does not allow to sell the unit (OutOfOrder) or is it even under construction and should reduce the house count (OutOfInventory)
- description (string, null) - The description text for the maintenance

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [MaintenanceModel](../../schemas/operations/MaintenanceModel.md) ; needs: id <- [OperationsMaintenancesGet](OperationsMaintenancesGet.md), [OperationsMaintenancesPost](OperationsMaintenancesPost.md)
