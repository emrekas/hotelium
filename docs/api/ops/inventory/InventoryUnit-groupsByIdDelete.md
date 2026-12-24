# DELETE /inventory/v1/unit-groups/{id}
InventoryUnit-groupsByIdDelete | service: inventory | tag: UnitGroup | kind: destructive
Summary: Delete a unit group
Use this call to delete a unit group.
Auth: oauth2, any of scopes: unitgroups.delete, setup.manage, admin | fine-grained permission: core.unit_groups.delete

## Parameters
- id (path, string, req) - The id of the unit group.

## Responses
204 Deletion of the unit group was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [InventoryUnit-groupsGet](InventoryUnit-groupsGet.md), [InventoryUnit-groupsPost](InventoryUnit-groupsPost.md)
