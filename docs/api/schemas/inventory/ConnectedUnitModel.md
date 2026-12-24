# inventory/ConnectedUnitModel
type: object | 2 ops

## Fields
- id (string, req) - The unit id
- name (string, req) [len 1..] - The name for the unit
- description (string, req) [len 1..] - The description for the unit
- unitGroupId (string, req) - The unit group id
- condition (string, req) enum: Clean|CleanToBeInspected|Dirty - The current status of the unit
- maxPersons (integer(int32), req) - Maximum number of persons for the unit

Nested in: [UnitItemModel](UnitItemModel.md), [UnitModel](UnitModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses inventory/ConnectedUnitModel`
