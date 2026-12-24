# GET /inventory/v1/units
InventoryUnitsGet | service: inventory | tag: Unit | kind: read
Summary: Get a units list
Get the list of units.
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
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- expand (query, array<string>, opt) enum: property|unitGroup|connectedUnits|actions - List of all embedded resources that should be expanded in the response. Possible values are: property, unitGroup, connectedUnits, actions. All other values will be silently ignored.

## Responses
200 Return all units. -> [UnitListModel](../../schemas/inventory/UnitListModel.md)
- units (array<[UnitItemModel](../../schemas/inventory/UnitItemModel.md)>, req) - List of units
  - id (string, req) - The unit id
  - name (string, req) [len 1..] - The name for the unit
  - description (string, req) [len 1..] - The description for the unit
  - property ([EmbeddedPropertyModel](../../schemas/inventory/EmbeddedPropertyModel.md), req)
  - unitGroup ([EmbeddedUnitGroupModel](../../schemas/inventory/EmbeddedUnitGroupModel.md))
  - connectingUnit ([EmbeddedUnitModel](../../schemas/inventory/EmbeddedUnitModel.md))
  - status ([UnitItemStatusModel](../../schemas/inventory/UnitItemStatusModel.md), req)
  - maxPersons (integer(int32), req) - Maximum number of persons for the unit
  - created (string(date-time), req) - Date of creation
  - archived (string(date-time), null) - Date when the unit was archived
  - isArchived (boolean, ro) - Whether the unit is archived or not. A unit is archived if the Archived property has a value.
  - attributes (array<[UnitAttributeModel](../../schemas/inventory/UnitAttributeModel.md)>, null) - Collection of user defined attributes of unit
  - connectedUnits (array<[ConnectedUnitModel](../../schemas/inventory/ConnectedUnitModel.md)>, null) - Collection of connected units
  - actions (array<[ActionModel[UnitAction,NotAllowedUnitActionReason]](../../schemas/inventory/ActionModel_UnitAction_NotAllowedUnitActionReason.md)>, null) - The list of actions for this unit
- count (integer(int64), req) - Total count of items
204 No units were found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [UnitListModel](../../schemas/inventory/UnitListModel.md) ; feeds: [BookingReservation-actionsByIdAssign-unitByUnitIdPut](../booking/BookingReservation-actionsByIdAssign-unitByUnitIdPut.md), [InventoryUnit-actionsByIdArchivePut](InventoryUnit-actionsByIdArchivePut.md), [InventoryUnit-attributesByIdDelete](InventoryUnit-attributesByIdDelete.md), [InventoryUnit-attributesByIdGet](InventoryUnit-attributesByIdGet.md), [InventoryUnit-attributesByIdHead](InventoryUnit-attributesByIdHead.md), [InventoryUnit-attributesByIdPatch](InventoryUnit-attributesByIdPatch.md), +6 more
