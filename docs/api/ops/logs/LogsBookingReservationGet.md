# GET /logs/v1/booking/reservation
LogsBookingReservationGet | service: logs | tag: BookingLogs | kind: read
Summary: Returns reservation change log entries sorted by the timestamp
Auth: oauth2, any of scopes: logs.read, admin | fine-grained permission: core.reservation_log.read

## Parameters
- reservationIds (query, array<string>, opt) - Filter the log entries by reservation IDs
- eventTypes (query, array<string>, opt) enum: Created|Amended|CheckedIn|CheckedOut|Canceled|SetToNoShow|CityTaxAdded|CityTaxRemoved|UnitAssigned|UnitUnassigned|PaymentAccountSet|PaymentAccountRemoved|InvoiceStatusChanged|Changed|CheckInReverted|UnitLocked|UnitUnlocked|PickedUpFromBlock - Filter the log entries by event types.
- clientIds (query, array<string>, opt) - Filter the log entries by client IDs (which application triggered this event)
- propertyIds (query, array<string>, opt) - Filter the log entries by property IDs
- subjectIds (query, array<string>, opt) - Filter the log entries by subject IDs (which user triggered this event)
- dateFilter (query, array<string>, opt) - Filter by event date and time You can provide an array of string expressions which all need to apply. Each expression has the form of 'OPERATION_VALUE' where VALUE needs to be of the valid format of the property type and OPERATION can be: 'eq' for equals 'neq' for not equals 'lt' for less than 'gt' for greater than 'lte' for less than or equals 'gte' for greater than or equals For instance 'eq_5' would mean the value should equal 5 'lte_7' would mean the value should be less than or equal to 7
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- expand (query, array<string>, opt) enum: changes - List of all embedded resources that should be expanded in the response. Possible values are: changes. All other values will be silently ignored.

## Responses
200 Success. -> [ReservationChangeLogListModel](../../schemas/logs/ReservationChangeLogListModel.md)
- logEntries (array<[ReservationChangeLogItemModel](../../schemas/logs/ReservationChangeLogItemModel.md)>, req) - List of the log entries.
  - reservationId (string, req) - The ID of the reservation
  - eventType (string, req) enum: Created|Amended|CheckedIn|CheckedOut|Canceled|SetToNoShow|CityTaxAdded|CityTaxRemoved|UnitAssigned|UnitUnassigned|PaymentAccountSet|PaymentAccountRemoved|InvoiceStatusChanged|Changed|CheckInReverted|UnitLocked|UnitUnlocked|PickedUpFromBlock - The type of the operation
  - changes (array<[ReservationChangeModel](../../schemas/logs/ReservationChangeModel.md)>, null) - The list of changes
  - clientId (string, req) [len 1..] - The ID of the client that triggered this event
  - propertyId (string, req) - The ID of the property
  - created (string(date-time), req) - Date and time when the operation has been executed
  - subjectId (string, null) - The ID of the user that triggered this event
- count (integer(int64), req) - Total count of items
204 No reservation change logs found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [ReservationChangeLogListModel](../../schemas/logs/ReservationChangeLogListModel.md)
