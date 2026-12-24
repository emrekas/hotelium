# PUT /inventory/v1/unit-groups/{id}
InventoryUnit-groupsByIdPut | service: inventory | tag: UnitGroup | kind: write
Summary: Replace a unit group
Use this call to modify a unit group.
Auth: oauth2, any of scopes: unitgroups.manage, setup.manage, admin | fine-grained permission: core.unit_groups.modify

## Parameters
- id (path, string, req) - The id of the unit group.

## Request body (required): [ReplaceUnitGroupModel](../../schemas/inventory/ReplaceUnitGroupModel.md)
- name (map<string,string>, req) - The name for the unit group
- description (map<string,string>, req) - The description for the unit group
- maxPersons (integer(int32)) - Maximum number of persons for the unit group. If this value is increased, the surcharges for the related rate plans must be specified in order for the rate plans to be sellable for the new possible occupancies.
- rank (integer(int32), null) [range 1..] - The unit group rank Restrictions: - Should be greater or equal to one
- connectedUnitGroups (array<[ReplaceConnectedUnitGroupModel](../../schemas/inventory/ReplaceConnectedUnitGroupModel.md)>, null) - The list of connected unit groups this unit group is composed of
  - unitGroupId (string, req) - The connected unit group id
  - memberCount (integer(int32), req) [range 1..] - The number of units for this connected unit group

## Responses
204 Replace of the unit group was successful.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [ReplaceUnitGroupModel](../../schemas/inventory/ReplaceUnitGroupModel.md) ; needs: id <- [InventoryUnit-groupsGet](InventoryUnit-groupsGet.md), [InventoryUnit-groupsPost](InventoryUnit-groupsPost.md)
