# inventory/UnitItemModel
type: object | 1 op

## Fields
- id (string, req) - The unit id
- name (string, req) [len 1..] - The name for the unit
- description (string, req) [len 1..] - The description for the unit
- property ([EmbeddedPropertyModel](EmbeddedPropertyModel.md), req)
- unitGroup ([EmbeddedUnitGroupModel](EmbeddedUnitGroupModel.md))
- connectingUnit ([EmbeddedUnitModel](EmbeddedUnitModel.md))
- status ([UnitItemStatusModel](UnitItemStatusModel.md), req)
- maxPersons (integer(int32), req) - Maximum number of persons for the unit
- created (string(date-time), req) - Date of creation
- archived (string(date-time), null) - Date when the unit was archived
- isArchived (boolean, ro) - Whether the unit is archived or not. A unit is archived if the Archived property has a value.
- attributes (array<[UnitAttributeModel](UnitAttributeModel.md)>, null) - Collection of user defined attributes of unit
- connectedUnits (array<[ConnectedUnitModel](ConnectedUnitModel.md)>, null) - Collection of connected units
- actions (array<[ActionModel[UnitAction,NotAllowedUnitActionReason]](ActionModel_UnitAction_NotAllowedUnitActionReason.md)>, null) - The list of actions for this unit

Nested in: [UnitListModel](UnitListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses inventory/UnitItemModel`
