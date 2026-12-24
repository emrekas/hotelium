# inventory/ReplaceConnectedUnitGroupModel
type: object | 1 op

## Fields
- unitGroupId (string, req) - The connected unit group id
- memberCount (integer(int32), req) [range 1..] - The number of units for this connected unit group

Nested in: [ReplaceUnitGroupModel](ReplaceUnitGroupModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses inventory/ReplaceConnectedUnitGroupModel`
