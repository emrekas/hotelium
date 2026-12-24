# inventory/UnitStatusModel
type: object | 1 op

## Fields
- isOccupied (boolean, req)
- condition (string, req) enum: Clean|CleanToBeInspected|Dirty
- maintenance ([UnitMaintenanceModel](UnitMaintenanceModel.md))

Nested in: [UnitModel](UnitModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses inventory/UnitStatusModel`
