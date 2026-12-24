# PATCH /operations/v1/maintenances/{id}
OperationsMaintenancesByIdPatch | service: operations | tag: Maintenance | kind: write
Summary: Modify a maintenance
You can only change maintenances which are in the future or still ongoing today.
Here is the list of operations that are currently allowed:
- Add, replace and remove Description
- Replace From and To. 'From' cannot be changed, if the maintenance started yesterday or before.
Auth: oauth2, any of scopes: maintenances.manage, admin | fine-grained permission: core.maintenances.modify

## Parameters
- id (path, string, req) - The ID of the maintenance.

## Request body (required): array<[Operation](../../schemas/operations/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 The maintenance was successfully modified.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/operations/Operation.md) ; needs: id <- [OperationsMaintenancesGet](OperationsMaintenancesGet.md), [OperationsMaintenancesPost](OperationsMaintenancesPost.md)
