# inventory/UnitItemStatusModel
type: object | 1 op

## Fields
- isOccupied (boolean, req)
- condition (string, req) enum: Clean|CleanToBeInspected|Dirty
- maintenance ([UnitItemMaintenanceModel](UnitItemMaintenanceModel.md))

Nested in: [UnitItemModel](UnitItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses inventory/UnitItemStatusModel`
