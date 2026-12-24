# GET /inventory/v1/unit-groups
InventoryUnit-groupsGet | service: inventory | tag: UnitGroup | kind: read
Summary: Get all unit groups, or all unit groups for a property
Get the list of unit groups.
Auth: oauth2, any of scopes: unitgroups.read, setup.read, setup.manage, admin | fine-grained permission: core.unit_groups.read

## Parameters
- propertyId (query, string, opt) - Return unit groups for specific property
- unitGroupTypes (query, array<string>, opt) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- expand (query, array<string>, opt) enum: property|connectedUnitGroups - List of all embedded resources that should be expanded in the response. Possible values are: property, connectedUnitGroups. All other values will be silently ignored.

## Responses
200 Return all unit groups. -> [UnitGroupListModel](../../schemas/inventory/UnitGroupListModel.md)
- unitGroups (array<[UnitGroupItemModel](../../schemas/inventory/UnitGroupItemModel.md)>, req) - List of unit groups
  - id (string, req) - The unit group id
  - code (string, req) - The code for the unit group that can be shown in reports and table views
  - name (string, req) [len 1..] - The name for the unit group
  - description (string, req) [len 1..] - The description for the unit group
  - memberCount (integer(int32), req) - Number of units in this group
  - maxPersons (integer(int32)) - Maximum number of persons for the unit group
  - rank (integer(int32), null) - The unit group rank
  - type (string, req) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - The unit group type
  - property ([EmbeddedPropertyModel](../../schemas/inventory/EmbeddedPropertyModel.md), req)
  - connectedUnitGroups (array<[ConnectedUnitGroupModel](../../schemas/inventory/ConnectedUnitGroupModel.md)>, null) - The list of connected unit groups this unit group is composed of
- count (integer(int64), req) - Total count of items
204 There are no unit groups found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [UnitGroupListModel](../../schemas/inventory/UnitGroupListModel.md) ; feeds: [AvailabilityUnit-groupsByIdPatch](../availability/AvailabilityUnit-groupsByIdPatch.md), [InventoryUnit-groupsByIdDelete](InventoryUnit-groupsByIdDelete.md), [InventoryUnit-groupsByIdGet](InventoryUnit-groupsByIdGet.md), [InventoryUnit-groupsByIdHead](InventoryUnit-groupsByIdHead.md), [InventoryUnit-groupsByIdPut](InventoryUnit-groupsByIdPut.md), [RateplanRate-plansPost](../rateplan/RateplanRate-plansPost.md)
