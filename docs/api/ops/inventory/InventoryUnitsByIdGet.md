# GET /inventory/v1/units/{id}
InventoryUnitsByIdGet | service: inventory | tag: Unit | kind: read
Summary: Get a unit
Get a unit by id.
Auth: oauth2, any of scopes: units.read, setup.read, setup.manage, admin | fine-grained permission: core.units.read

## Parameters
- id (path, string, req) - The id of the unit.
- languages (query, array<string>, opt) - 'all' or comma separated list of two-letter language codes (ISO Alpha-2)
- expand (query, array<string>, opt) enum: property|unitGroup|connectedUnits|actions - List of all embedded resources that should be expanded in the response. Possible values are: property, unitGroup, connectedUnits, actions. All other values will be silently ignored.

## Responses
200 Return all the unit data. -> [UnitModel](../../schemas/inventory/UnitModel.md)
- id (string, req) - The unit id
- name (string, req) [len 1..] - The name for the unit
- description (map<string,string>, req) - The description for the unit
- property ([EmbeddedPropertyModel](../../schemas/inventory/EmbeddedPropertyModel.md), req)
  - id (string, req) - The property id
  - code (string, null) - The code for the property that can be shown in reports and table views
  - name (string, null) - The name for the property
  - description (string, ro, null) - The description for the property
- unitGroup ([EmbeddedUnitGroupModel](../../schemas/inventory/EmbeddedUnitGroupModel.md))
  - id (string, req) - The unit group id
  - code (string, null) - The code for the unit group that can be shown in reports and table views
  - name (string, null) - The name for the unit group
  - description (string, null) - The description for the unit group
  - type (string, null) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - The unit group type
- connectingUnit ([EmbeddedUnitModel](../../schemas/inventory/EmbeddedUnitModel.md))
  - id (string, req) - The unit id
  - name (string, null) - The name for the unit
  - description (string, null) - The description for the unit
  - unitGroupId (string, null) - The unit group id
- status ([UnitStatusModel](../../schemas/inventory/UnitStatusModel.md), req)
  - isOccupied (boolean, req)
  - condition (string, req) enum: Clean|CleanToBeInspected|Dirty
  - maintenance ([UnitMaintenanceModel](../../schemas/inventory/UnitMaintenanceModel.md))
- maxPersons (integer(int32), req) - Maximum number of persons for the unit
- created (string(date-time), req) - Date of creation
- archived (string(date-time), null) - Date when the unit was archived
- isArchived (boolean, ro) - Indicates whether the unit is archived. A unit is archived if the Archived property has a value.
- attributes (array<[UnitAttributeModel](../../schemas/inventory/UnitAttributeModel.md)>, null) - Collection of user defined attributes of unit
  - id (string, req) - Id of unit attribute
  - name (string, req) [len 1..] - The name of the unit attribute
  - description (string, null) - Description of unit attribute
- connectedUnits (array<[ConnectedUnitModel](../../schemas/inventory/ConnectedUnitModel.md)>, null) - Collection of connected units
  - id (string, req) - The unit id
  - name (string, req) [len 1..] - The name for the unit
  - description (string, req) [len 1..] - The description for the unit
  - unitGroupId (string, req) - The unit group id
  - condition (string, req) enum: Clean|CleanToBeInspected|Dirty - The current status of the unit
  - maxPersons (integer(int32), req) - Maximum number of persons for the unit
- actions (array<[ActionModel[UnitAction,NotAllowedUnitActionReason]](../../schemas/inventory/ActionModel_UnitAction_NotAllowedUnitActionReason.md)>, null) - The list of actions for this unit
  - action (string, req) enum: Delete|Archive
  - isAllowed (boolean, req)
  - reasons (array<[ActionReasonModel[NotAllowedUnitActionReason]](../../schemas/inventory/ActionReasonModel_NotAllowedUnitActionReason.md)>, null)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [UnitModel](../../schemas/inventory/UnitModel.md) ; needs: id <- [AvailabilityReservationsByIdUnitsGet](../availability/AvailabilityReservationsByIdUnitsGet.md), [AvailabilityUnitsGet](../availability/AvailabilityUnitsGet.md), [InventoryUnitsGet](InventoryUnitsGet.md) ; feeds: [InventoryUnit-attributesByIdDelete](InventoryUnit-attributesByIdDelete.md), [InventoryUnit-attributesByIdGet](InventoryUnit-attributesByIdGet.md), [InventoryUnit-attributesByIdHead](InventoryUnit-attributesByIdHead.md), [InventoryUnit-attributesByIdPatch](InventoryUnit-attributesByIdPatch.md)
