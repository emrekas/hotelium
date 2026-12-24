# operations/MaintenanceItemModel
type: object | 1 op

## Fields
- id (string, req) - The id for the scheduled maintenance
- unit ([EmbeddedUnitModel](EmbeddedUnitModel.md), req)
- from (string(date-time), req) - Date and time the scheduled maintenance window starts
- to (string(date-time), req) - Date and time the scheduled maintenance window ends
- type (string, req) enum: OutOfService|OutOfOrder|OutOfInventory - The type of maintenance that is planned for the unit. A small repair (OutOfService), a bigger disfunction that does not allow to sell the unit (OutOfOrder) or is it even under construction and should reduce the house count (OutOfInventory)
- description (string, null) - The description text for the maintenance

Nested in: [MaintenanceListModel](MaintenanceListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses operations/MaintenanceItemModel`
