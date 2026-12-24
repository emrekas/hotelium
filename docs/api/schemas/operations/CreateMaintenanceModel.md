# operations/CreateMaintenanceModel
type: object | 2 ops
With this request you can create a maintenance window for a unit

## Fields
- unitId (string, req) - The id of the unit
- from (string(date-time), req) - Date and time the maintenance begins. Has to be today or on a day in the future
- to (string(date-time), req) - Date and time the maintenance ends. Has to be later than from
- type (string, req) enum: OutOfService|OutOfOrder|OutOfInventory - The type of maintenance that is planned for the unit. A small repair (OutOfService), a bigger disfunction that does not allow to sell the unit (OutOfOrder) or is it under construction (OutOfInventory)
- description (string, null) - Description of the maintenance

Example: {"description":"The remote control for the TV needs to be replaced.","from":"2026-11-17T12:23:38+01:00","to":"2026-11-19T12:23:38+01:00","type":"OutOfService","unitId":"MUC-JQI"}

Used by (request): [OperationsMaintenancesPost](../../ops/operations/OperationsMaintenancesPost.md)
Nested in: [BulkCreateMaintenancesModel](BulkCreateMaintenancesModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses operations/CreateMaintenanceModel`
