# operations/BulkCreateMaintenancesModel
type: object | 1 op

## Fields
- maintenances (array<[CreateMaintenanceModel](CreateMaintenanceModel.md)>, req) - The list of maintenances

Example: {"maintenances":[{"description":"The remote control for the TV needs to be replaced.","from":"2026-11-17T12:23:38+01:00","to":"2026-11-19T12:23:38+01:00","type":"OutOfService","unitId":"MUC-JQI"},{"description":"The remote control for the TV needs to be replaced.","from":"2026-11-17T12:23:38+01:00","to":"2026-11-19T12:23:38+01:00","type":"OutOfService","unitId":"MUC-MTA"}]}

Used by (request): [OperationsMaintenancesBulkPost](../../ops/operations/OperationsMaintenancesBulkPost.md)
