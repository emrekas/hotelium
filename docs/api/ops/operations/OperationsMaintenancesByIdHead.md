# HEAD /operations/v1/maintenances/{id}
OperationsMaintenancesByIdHead | service: operations | tag: Maintenance | kind: read
Summary: Check if a maintenance exists
Check if a maintenance exists by ID.
Auth: oauth2, any of scopes: maintenances.read, maintenances.manage, admin | fine-grained permission: core.maintenances.read

## Parameters
- id (path, string, req) - The ID of the maintenance.

## Responses
200 The maintenance exists.

## Errors
standard: 400 401 403 404 499 500 503 (see ../../errors.md)

Related: needs: id <- [OperationsMaintenancesGet](OperationsMaintenancesGet.md), [OperationsMaintenancesPost](OperationsMaintenancesPost.md)
