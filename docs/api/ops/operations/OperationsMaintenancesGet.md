# GET /operations/v1/maintenances
OperationsMaintenancesGet | service: operations | tag: Maintenance | kind: read
Summary: Get list of maintenances
Get a list of maintenances matching your filter.
Auth: oauth2, any of scopes: maintenances.read, maintenances.manage, admin | fine-grained permission: core.maintenances.read

## Parameters
- propertyId (query, string, opt) - Filter result by property id
- unitId (query, string, opt) - Filter result by unit id
- from (query, string(date-time), opt) - Filter all maintenance windows that end after the specified date and time
- to (query, string(date-time), opt) - Filter all maintenance windows that start before the specified date and time
- types (query, array<string>, opt) enum: OutOfService|OutOfOrder|OutOfInventory - Filter result by maintenance types
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- expand (query, array<string>, opt) enum: unit - List of all embedded resources that should be expanded in the response. Possible values are: unit. All other values will be silently ignored.

## Responses
200 Return all maintenances. -> [MaintenanceListModel](../../schemas/operations/MaintenanceListModel.md)
- maintenances (array<[MaintenanceItemModel](../../schemas/operations/MaintenanceItemModel.md)>, req) - List of maintenances
  - id (string, req) - The id for the scheduled maintenance
  - unit ([EmbeddedUnitModel](../../schemas/operations/EmbeddedUnitModel.md), req)
  - from (string(date-time), req) - Date and time the scheduled maintenance window starts
  - to (string(date-time), req) - Date and time the scheduled maintenance window ends
  - type (string, req) enum: OutOfService|OutOfOrder|OutOfInventory - The type of maintenance that is planned for the unit. A small repair (OutOfService), a bigger disfunction that does not allow to sell the unit (OutOfOrder) or is it even under construction and should reduce the house count (OutOfInventory)
  - description (string, null) - The description text for the maintenance
- count (integer(int64), req) - Total count of items
204 No maintenances for this unit could be found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [MaintenanceListModel](../../schemas/operations/MaintenanceListModel.md) ; feeds: [OperationsMaintenancesByIdDelete](OperationsMaintenancesByIdDelete.md), [OperationsMaintenancesByIdGet](OperationsMaintenancesByIdGet.md), [OperationsMaintenancesByIdHead](OperationsMaintenancesByIdHead.md), [OperationsMaintenancesByIdPatch](OperationsMaintenancesByIdPatch.md)
