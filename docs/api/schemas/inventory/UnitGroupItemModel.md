# inventory/UnitGroupItemModel
type: object | 1 op

## Fields
- id (string, req) - The unit group id
- code (string, req) - The code for the unit group that can be shown in reports and table views
- name (string, req) [len 1..] - The name for the unit group
- description (string, req) [len 1..] - The description for the unit group
- memberCount (integer(int32), req) - Number of units in this group
- maxPersons (integer(int32)) - Maximum number of persons for the unit group
- rank (integer(int32), null) - The unit group rank
- type (string, req) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - The unit group type
- property ([EmbeddedPropertyModel](EmbeddedPropertyModel.md), req)
- connectedUnitGroups (array<[ConnectedUnitGroupModel](ConnectedUnitGroupModel.md)>, null) - The list of connected unit groups this unit group is composed of

Nested in: [UnitGroupListModel](UnitGroupListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses inventory/UnitGroupItemModel`
