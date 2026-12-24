# GET /logs/v1/finance/folio
LogsFinanceFolioGet | service: logs | tag: FinanceLogs | kind: read
Summary: Returns folio change log entries sorted by the timestamp.
Auth: oauth2, any of scopes: logs.read, admin | fine-grained permission: core.folio_log.read

## Parameters
- folioIds (query, array<string>, opt) - Filter the log entries by folio IDs
- eventTypes (query, array<string>, opt) enum: Created|ChargePosted|TransitoryChargePosted|AllowancePosted|PaymentPosted|ChargeMovedFromFolio|TransitoryChargeMovedFromFolio|PaymentMovedFromFolio|ChargeMovedToFolio|TransitoryChargeMovedToFolio|PaymentMovedToFolio|Closed|Reopened|Deleted|DebitorChanged|AllowanceMovedFromFolio|AllowanceMovedToFolio|RefundPosted|RefundMovedFromFolio|RefundMovedToFolio|InvoiceCreated|InvoiceCanceled|InvoicePaid|ChargesChanged|PaymentAdded|PaymentFailed|PaymentCanceled|RefundAdded|RefundFailed|InvoiceWrittenOff|DepositItemAdded|DepositItemChanged|DepositItemDeleted|InvoiceFailed - Filter the log entries by event types.
- clientIds (query, array<string>, opt) - Filter the log entries by client IDs (which application triggered this event)
- propertyIds (query, array<string>, opt) - Filter the log entries by property IDs
- subjectIds (query, array<string>, opt) - Filter the log entries by subject IDs (which user triggered this event)
- dateFilter (query, array<string>, opt) - Filter by event date and time You can provide an array of string expressions which all need to apply. Each expression has the form of 'OPERATION_VALUE' where VALUE needs to be of the valid format of the property type and OPERATION can be: 'eq' for equals 'neq' for not equals 'lt' for less than 'gt' for greater than 'lte' for less than or equals 'gte' for greater than or equals For instance 'eq_5' would mean the value should equal 5 'lte_7' would mean the value should be less than or equal to 7
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Success. -> [FolioChangeLogListModel](../../schemas/logs/FolioChangeLogListModel.md)
- logEntries (array<[FolioChangeLogItemModel](../../schemas/logs/FolioChangeLogItemModel.md)>, req) - List of the log entries.
  - folioId (string, req) - The ID of the folio
  - eventType (string, req) enum: Created|ChargePosted|TransitoryChargePosted|AllowancePosted|PaymentPosted|ChargeMovedFromFolio|TransitoryChargeMovedFromFolio|PaymentMovedFromFolio|ChargeMovedToFolio|TransitoryChargeMovedToFolio|PaymentMovedToFolio|Closed|Reopened|Deleted|DebitorChanged|AllowanceMovedFromFolio|AllowanceMovedToFolio|RefundPosted|RefundMovedFromFolio|RefundMovedToFolio|InvoiceCreated|InvoiceCanceled|InvoicePaid|ChargesChanged|PaymentAdded|PaymentFailed|PaymentCanceled|RefundAdded|RefundFailed|InvoiceWrittenOff|DepositItemAdded|DepositItemChanged|DepositItemDeleted|InvoiceFailed - The type of the operation
  - relatedEntityId (string, null) - The ID of related entity, if there is any (e.g. the ID of the charge posted)
  - relatedEntityDescription (string, null) - The description of related entity, if there is any (e.g. the name of the charge posted or the payment method)
  - amount ([MonetaryValueModel](../../schemas/logs/MonetaryValueModel.md))
  - clientId (string, req) [len 1..] - The ID of the client that triggered this event
  - serviceDate (string(date), null) - The date the service is expected to be provided
  - propertyId (string, req) - The ID of the property
  - created (string(date-time), req) - Date and time when the operation has been executed
  - subjectId (string, null) - The ID of the user that triggered this event
- count (integer(int64), req) - Total count of items
204 No folio change logs found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [FolioChangeLogListModel](../../schemas/logs/FolioChangeLogListModel.md)
