# POST /inventory/v1/unit-groups
InventoryUnit-groupsPost | service: inventory | tag: UnitGroup | kind: write
Summary: Create a unit group
Use this call to create a new unit group.
Auth: oauth2, any of scopes: unitgroups.create, setup.manage, admin | fine-grained permission: core.unit_groups.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateUnitGroupModel](../../schemas/inventory/CreateUnitGroupModel.md)
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the unit group that can be shown in reports and table views
- propertyId (string, req) - The id of the property where unit group will be created
- name (map<string,string>, req) - The name for the unit group
- description (map<string,string>, req) - The description for the unit group
- maxPersons (integer(int32), req) [range 1..] - Maximum number of persons for the unit group
- rank (integer(int32), null) [range 1..] - The unit group rank Restrictions: - Should be greater or equal to one
- type (string, null) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot - The unit group type
- connectedUnitGroups (array<[CreateConnectedUnitGroupModel](../../schemas/inventory/CreateConnectedUnitGroupModel.md)>, null) - The list of connected unit groups this unit group is composed of
  - unitGroupId (string, req) - The connected unit group id
  - memberCount (integer(int32), req) [range 1..] - The number of units for this connected unit group

## Responses
201 Creation of the new unit group was successful. -> [UnitGroupCreatedModel](../../schemas/inventory/UnitGroupCreatedModel.md) [headers: Location]
- id (string, req) - The unit group id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateUnitGroupModel](../../schemas/inventory/CreateUnitGroupModel.md), [UnitGroupCreatedModel](../../schemas/inventory/UnitGroupCreatedModel.md) ; needs: body.propertyId <- [InventoryPropertiesGet](InventoryPropertiesGet.md), [InventoryPropertiesPost](InventoryPropertiesPost.md) ; feeds: [AvailabilityUnit-groupsByIdPatch](../availability/AvailabilityUnit-groupsByIdPatch.md), [InventoryUnit-groupsByIdDelete](InventoryUnit-groupsByIdDelete.md), [InventoryUnit-groupsByIdGet](InventoryUnit-groupsByIdGet.md), [InventoryUnit-groupsByIdHead](InventoryUnit-groupsByIdHead.md), [InventoryUnit-groupsByIdPut](InventoryUnit-groupsByIdPut.md), [RateplanRate-plansPost](../rateplan/RateplanRate-plansPost.md)
