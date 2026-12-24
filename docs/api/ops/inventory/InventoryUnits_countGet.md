# GET /inventory/v1/units/$count
InventoryUnits$countGet | service: inventory | tag: Unit | kind: read
Summary: Returns number of units
Returns number of units matching the filter criteria
Auth: oauth2, any of scopes: units.read, setup.read, setup.manage, admin | fine-grained permission: core.units.read

## Parameters
- propertyId (query, string, opt) - Return units for specific property
- unitGroupId (query, string, opt) - Return units for the specific unit group - DEPRECATED: This property will be removed 20.04.2022. Use `UnitGroupIds` instead
- unitGroupIds (query, array<string>, opt) - Return units with the specific unit groups
- unitAttributeIds (query, array<string>, opt) - Return units with the specific unit attributes
- isOccupied (query, boolean, opt) - Return only occupied or vacant units
- maintenanceType (query, string, opt) enum: OutOfService|OutOfOrder|OutOfInventory - Return units with the specific maintenance type
- condition (query, string, opt) enum: Clean|CleanToBeInspected|Dirty - Return units with a specific condition
- textSearch (query, string, opt) - This will filter all units where the provided text is contained in the unit name. The search is case insensitive.
- status (query, string, opt) enum: Active|Archived|All - Return active units, archived units, or all units. Defaults to active.

## Responses
200 Success -> [CountModel](../../schemas/inventory/CountModel.md)
- count (integer(int64), req)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CountModel](../../schemas/inventory/CountModel.md) ; also used by: CountModel: [InventoryProperties$countGet](InventoryProperties_countGet.md), [InventoryUnit-groups$countGet](InventoryUnit-groups_countGet.md)
