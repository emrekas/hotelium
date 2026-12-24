# inventory/UnitItemMaintenanceModel
type: object | 1 op

## Fields
- id (string, req) - The id for the scheduled maintenance
- type (string, req) enum: OutOfService|OutOfOrder|OutOfInventory - The type of maintenance that is planned for the unit. A small repair (OutOfService), a bigger disfunction that does not allow to sell the unit (OutOfOrder) or is it even under construction and should reduce the house count (OutOfInventory)

Nested in: [UnitItemStatusModel](UnitItemStatusModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses inventory/UnitItemMaintenanceModel`
