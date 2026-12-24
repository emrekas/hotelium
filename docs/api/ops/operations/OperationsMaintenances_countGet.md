# GET /operations/v1/maintenances/$count
OperationsMaintenances$countGet | service: operations | tag: Maintenance | kind: read
Summary: Returns number of maintenances
Returns the number of maintenances matching your filter.
Auth: oauth2, any of scopes: maintenances.read, maintenances.manage, admin | fine-grained permission: core.maintenances.read

## Parameters
- propertyId (query, string, opt) - Filter result by property id
- unitId (query, string, opt) - Filter result by unit id
- from (query, string(date-time), opt) - Filter all maintenance windows that end after the specified date and time
- to (query, string(date-time), opt) - Filter all maintenance windows that start before the specified date and time
- types (query, array<string>, opt) enum: OutOfService|OutOfOrder|OutOfInventory - Filter result by maintenance types

## Responses
200 Count of maintenances -> [CountModel](../../schemas/operations/CountModel.md)
- count (integer(int64), req)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CountModel](../../schemas/operations/CountModel.md)
