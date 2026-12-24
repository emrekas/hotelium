# inventory/ConnectedUnitGroupModel
type: object | 2 ops

## Fields
- id (string, req) - The unit group id
- name (string, req) [len 1..] - The name for the unit group
- description (string, req) [len 1..] - The description for the unit group
- memberCount (integer(int32), req) - The number of units taken from this connected unit group
- maxPersons (integer(int32)) - Maximum number of persons for the unit group

Nested in: [UnitGroupItemModel](UnitGroupItemModel.md), [UnitGroupModel](UnitGroupModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses inventory/ConnectedUnitGroupModel`
