# HEAD /inventory/v1/unit-groups/{id}
InventoryUnit-groupsByIdHead | service: inventory | tag: UnitGroup | kind: read
Summary: Check if a unit group exists
Check if a unit group exists by id.
Auth: oauth2, any of scopes: unitgroups.read, setup.read, setup.manage, admin | fine-grained permission: core.unit_groups.read

## Parameters
- id (path, string, req) - The id of the unit group.

## Responses
200 The unit group exists.

## Errors
standard: 400 401 403 404 499 500 503 (see ../../errors.md)

Related: needs: id <- [InventoryUnit-groupsGet](InventoryUnit-groupsGet.md), [InventoryUnit-groupsPost](InventoryUnit-groupsPost.md)
