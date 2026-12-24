# GET /logs/v1/finance/transactions-export
LogsFinanceTransactions-exportGet | service: logs | tag: FinanceLogs | kind: read
Summary: Returns the audit log for all accounting exports that have been done.
Returns the audit log for all exports if accounting data that have been done.
Auth: oauth2, any of scopes: logs.read, admin | fine-grained permission: core.transactions_export_log.read

## Parameters
- types (query, array<string>, opt) enum: Raw|Aggregate|AggregatePairs - Filter the log entries by export log types.
- propertyIds (query, array<string>, opt) - Filter the log entries by property IDs
- subjectIds (query, array<string>, opt) - Filter the log entries by subject IDs (which user triggered this event)
- dateFilter (query, array<string>, opt) - Filter by event date and time You can provide an array of string expressions which all need to apply. Each expression has the form of 'OPERATION_VALUE' where VALUE needs to be of the valid format of the property type and OPERATION can be: 'eq' for equals 'neq' for not equals 'lt' for less than 'gt' for greater than 'lte' for less than or equals 'gte' for greater than or equals For instance 'eq_5' would mean the value should equal 5 'lte_7' would mean the value should be less than or equal to 7
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Success. -> [TransactionsExportLogListModel](../../schemas/logs/TransactionsExportLogListModel.md)
- logEntries (array<[TransactionsExportLogItemModel](../../schemas/logs/TransactionsExportLogItemModel.md)>, req) - List of the log entries.
  - periodStart (string(date-time), req) - Export params - period start
  - periodEnd (string(date-time), req) - Export params - period end
  - type (string, req) enum: Raw|Aggregate|AggregatePairs - Export params - export type
  - clientId (string, null) - The ID of the client that triggered this event
  - propertyId (string, req) - The ID of the property
  - created (string(date-time), req) - Date and time when the operation has been executed
  - subjectId (string, null) - The ID of the user that triggered this event
- count (integer(int64), req) - Total count of items
204 No transactions export logs found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [TransactionsExportLogListModel](../../schemas/logs/TransactionsExportLogListModel.md)
