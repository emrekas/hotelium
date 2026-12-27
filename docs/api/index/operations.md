# operations (10 ops)
Back: [index.md](../index.md) | Op files: `../ops/operations/<opId>.md` | Schemas: `../schemas/operations/<Name>.md`
Line: `METHOD /path - summary [operationId] -> ResponseSchema | kind | req: params | body: Schema (?=optional)`

### Maintenance
GET /operations/v1/maintenances - Get list of maintenances [OperationsMaintenancesGet] -> MaintenanceListModel | R
POST /operations/v1/maintenances - Create a new maintenance window [OperationsMaintenancesPost] -> MaintenanceCreatedModel | W | body: CreateMaintenanceModel
GET /operations/v1/maintenances/$count - Returns number of maintenances [OperationsMaintenances$countGet] -> CountModel | R
POST /operations/v1/maintenances/bulk - Create multiple maintenances [OperationsMaintenancesBulkPost] -> BulkMaintenancesCreatedModel | W | body: BulkCreateMaintenancesModel
GET /operations/v1/maintenances/{id} - Get a specific maintenance [OperationsMaintenancesByIdGet] -> MaintenanceModel | R | req: id
DELETE /operations/v1/maintenances/{id} - Delete a maintenance [OperationsMaintenancesByIdDelete] -> 204 | D | req: id
PATCH /operations/v1/maintenances/{id} - Modify a maintenance [OperationsMaintenancesByIdPatch] -> 204 | W | req: id | body: Operation[]
HEAD /operations/v1/maintenances/{id} - Check if a maintenance exists [OperationsMaintenancesByIdHead] -> 200 | R | req: id
### Operations
PUT /operations/v1/night-audit - Performs the night audit for one property. [OperationsNight-auditPut] -> 204 | W | req: propertyId
PUT /operations/v1/units-condition - Change the condition of a unit [OperationsUnits-conditionPut] -> 204 | W | body: ReplaceUnitConditionListModel
