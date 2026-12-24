# availability/AvailableUnitItemStatusModel
type: object | 2 ops

## Fields
- isOccupied (boolean, req)
- condition (string, req) enum: Clean|CleanToBeInspected|Dirty
- maintenanceType (string, null) enum: OutOfService|OutOfOrder|OutOfInventory

Nested in: [AvailableUnitItemModel](AvailableUnitItemModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses availability/AvailableUnitItemStatusModel`
