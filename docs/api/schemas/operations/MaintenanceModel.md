# operations/MaintenanceModel
type: object | 1 op

## Fields
- id (string, req) - The id for the scheduled maintenance
- unit ([EmbeddedUnitModel](EmbeddedUnitModel.md), req)
- from (string(date-time), req) - Date and time the scheduled maintenance window starts
- to (string(date-time), req) - Date and time the scheduled maintenance window ends
- type (string, req) enum: OutOfService|OutOfOrder|OutOfInventory - The type of maintenance that is planned for the unit. A small repair (OutOfService), a bigger disfunction that does not allow to sell the unit (OutOfOrder) or is it even under construction and should reduce the house count (OutOfInventory)
- description (string, null) - The description text for the maintenance

Example: {"description":"The remote control for the TV needs to be replaced.","from":"2026-11-17T12:23:38+01:00","id":"APALEO.API.MODULES.COMMON.MODELS.REFERENCES.EMBEDDEDUNITMODEL-SGHZD","to":"2026-11-19T12:23:38+01:00","type":"OutOfService","unit":{"description":"Double room","id":"MUC-JQI","name":"A.102","unitGroupId":"MUC-DBL"}}

Used by (response): [OperationsMaintenancesByIdGet](../../ops/operations/OperationsMaintenancesByIdGet.md)
