# logs/NightAuditLogListModel
type: object | 1 op

## Fields
- logEntries (array<[NightAuditLogItemModel](NightAuditLogItemModel.md)>, req) - List of the log entries.
- count (integer(int64), req) - Total count of items

Example: {"count":2,"logEntries":[{"created":"2026-11-17T12:23:38.2913551+01:00","ended":"2026-11-17T12:23:38.2913551+01:00","propertyId":"MUC","setReservationsToNoShow":false,"status":"Success","subjectId":"d4f55fe0-672c-43d9-839a-7d57489475df"}]}

Used by (response): [LogsFinanceNight-auditGet](../../ops/logs/LogsFinanceNight-auditGet.md)
