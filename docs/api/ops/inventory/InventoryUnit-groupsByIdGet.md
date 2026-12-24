# GET /inventory/v1/unit-groups/{id}
InventoryUnit-groupsByIdGet | service: inventory | tag: UnitGroup | kind: read
Summary: Get a unit group
Get a unit group by id.
Auth: oauth2, any of scopes: unitgroups.read, setup.read, setup.manage, admin | fine-grained permission: core.unit_groups.read

## Parameters
- id (path, string, req) - The id of the unit group.
- languages (query, array<string>, opt) - 'all' or comma separated list of two-letter language codes (ISO Alpha-2)
- expand (query, array<string>, opt) enum: property|connectedUnitGroups - List of all embedded resources that should be expanded in the response. Possible values are: property, connectedUnitGroups. All other values will be silently ignored.

## Responses
200 Return all the unit group data. -> [UnitGroupModel](../../schemas/inventory/UnitGroupModel.md)
- id (string, req) - The unit group id
- code (string, req) - The code for the unit group that can be shown in reports and table views
- property ([EmbeddedPropertyModel](../../schemas/inventory/EmbeddedPropertyModel.md), req)
  - id (string, req) - The property id
  - code (string, null) - The code for the property that can be shown in reports and table views
  - name (string, null) - The name for the property
  - description (string, ro, null) - The description for the property
- name (map<string,string>, req) - The name for the unit group
- memberCount (integer(int32), req) - Number of units in this group
- description (map<string,string>, req) - The description for the unit group
- maxPersons (integer(int32), req) - Maximum number of persons for the unit group
- rank (integer(int32), null) - The unit group rank
- type (string, req) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - The unit group type
- connectedUnitGroups (array<[ConnectedUnitGroupModel](../../schemas/inventory/ConnectedUnitGroupModel.md)>, null) - The list of connected unit groups this unit group is composed of
  - id (string, req) - The unit group id
  - name (string, req) [len 1..] - The name for the unit group
  - description (string, req) [len 1..] - The description for the unit group
  - memberCount (integer(int32), req) - The number of units taken from this connected unit group
  - maxPersons (integer(int32)) - Maximum number of persons for the unit group

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [UnitGroupModel](../../schemas/inventory/UnitGroupModel.md) ; needs: id <- [InventoryUnit-groupsGet](InventoryUnit-groupsGet.md), [InventoryUnit-groupsPost](InventoryUnit-groupsPost.md)
