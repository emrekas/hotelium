# availability/MaintenanceModel
type: object | 1 op

## Fields
- outOfService (integer(int32), req) - The number of units which are out of service
- outOfOrder (integer(int32), req) - The number of units which are out of order
- outOfInventory (integer(int32), req) - The number of units which are out of inventory

Nested in: [PropertyAvailabilityModel](PropertyAvailabilityModel.md), [UnitGroupAvailabilityItemModel](UnitGroupAvailabilityItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses availability/MaintenanceModel`
