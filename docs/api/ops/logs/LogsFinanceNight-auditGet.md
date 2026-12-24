# GET /logs/v1/finance/night-audit
LogsFinanceNight-auditGet | service: logs | tag: FinanceLogs | kind: read
Summary: Returns the night audit logs.
Returns a log of all night audits
Newest log entries are returned first.
Auth: oauth2, any of scopes: logs.read, admin | fine-grained permission: core.night_audit_log.read

## Parameters
- statuses (query, array<string>, opt) enum: InProgress|Success|Failure - Filter the log entries by status.
- propertyIds (query, array<string>, opt) - Filter the log entries by property IDs
- subjectIds (query, array<string>, opt) - Filter the log entries by subject IDs (which user triggered this event)
- dateFilter (query, array<string>, opt) - Filter by event date and time You can provide an array of string expressions which all need to apply. Each expression has the form of 'OPERATION_VALUE' where VALUE needs to be of the valid format of the property type and OPERATION can be: 'eq' for equals 'neq' for not equals 'lt' for less than 'gt' for greater than 'lte' for less than or equals 'gte' for greater than or equals For instance 'eq_5' would mean the value should equal 5 'lte_7' would mean the value should be less than or equal to 7
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Success. -> [NightAuditLogListModel](../../schemas/logs/NightAuditLogListModel.md)
- logEntries (array<[NightAuditLogItemModel](../../schemas/logs/NightAuditLogItemModel.md)>, req) - List of the log entries.
  - ended (string(date-time), req) - Date and time when the night audit ended
  - setReservationsToNoShow (boolean, req) - Night audit settings - whether reservations were set to no-show
  - status (string, req) enum: InProgress|Success|Failure - The status of the night audit
  - failureCode (string, null) enum: None|ProcessNoShowsFailed|ProcessFoliosFailed|ProcessOccupiedUnitsFailed|Unknown - Failure code of the night audit
  - failureReason (string, null) - Why the night audit failed
  - reservationIdsSetToNoShow (array<string>, null) - List of reservations that were set to no-show
  - propertyId (string, req) - The ID of the property
  - created (string(date-time), req) - Date and time when the operation has been executed
  - subjectId (string, null) - The ID of the user that triggered this event
- count (integer(int64), req) - Total count of items
204 No night audit logs found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [NightAuditLogListModel](../../schemas/logs/NightAuditLogListModel.md)
