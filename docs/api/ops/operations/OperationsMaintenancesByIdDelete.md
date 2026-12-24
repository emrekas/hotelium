# DELETE /operations/v1/maintenances/{id}
OperationsMaintenancesByIdDelete | service: operations | tag: Maintenance | kind: destructive
Summary: Delete a maintenance
Use this call to delete a maintenance. It is not possible to delete maintenances that started yesterday or earlier.
Auth: oauth2, any of scopes: maintenances.delete, maintenances.manage, admin | fine-grained permission: core.maintenances.delete

## Parameters
- id (path, string, req) - The ID of the maintenance.

## Responses
204 Deletion of the maintenance was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [OperationsMaintenancesGet](OperationsMaintenancesGet.md), [OperationsMaintenancesPost](OperationsMaintenancesPost.md)
