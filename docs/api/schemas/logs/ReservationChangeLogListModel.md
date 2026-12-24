# logs/ReservationChangeLogListModel
type: object | 1 op

## Fields
- logEntries (array<[ReservationChangeLogItemModel](ReservationChangeLogItemModel.md)>, req) - List of the log entries.
- count (integer(int64), req) - Total count of items

Example: {"count":1,"logEntries":[{"clientId":"app-apaleo","created":"2026-11-17T12:23:38.2913551+01:00","eventType":"Created","propertyId":"MUC","reservationId":"XFDRTG-1","subjectId":"d4f55fe0-672c-43d9-839a-7d57489475df"}]}

Used by (response): [LogsBookingReservationGet](../../ops/logs/LogsBookingReservationGet.md)
