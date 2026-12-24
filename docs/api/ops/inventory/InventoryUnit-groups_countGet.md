# GET /inventory/v1/unit-groups/$count
InventoryUnit-groups$countGet | service: inventory | tag: UnitGroup | kind: read
Summary: Returns number of unit groups
Returns number of unit groups matching the filter criteria
Auth: oauth2, any of scopes: unitgroups.read, setup.read, setup.manage, admin | fine-grained permission: core.unit_groups.read

## Parameters
- propertyId (query, string, opt) - Return unit groups for specific property
- unitGroupTypes (query, array<string>, opt) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other

## Responses
200 Success -> [CountModel](../../schemas/inventory/CountModel.md)
- count (integer(int64), req)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CountModel](../../schemas/inventory/CountModel.md) ; also used by: CountModel: [InventoryProperties$countGet](InventoryProperties_countGet.md), [InventoryUnits$countGet](InventoryUnits_countGet.md)
