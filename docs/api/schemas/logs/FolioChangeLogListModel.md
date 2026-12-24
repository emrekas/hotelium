# logs/FolioChangeLogListModel
type: object | 1 op

## Fields
- logEntries (array<[FolioChangeLogItemModel](FolioChangeLogItemModel.md)>, req) - List of the log entries.
- count (integer(int64), req) - Total count of items

Example: {"count":1,"logEntries":[{"amount":{"amount":10,"currency":"EUR"},"clientId":"app-apaleo","created":"2026-11-17T12:23:38.2913551+01:00","eventType":"ChargePosted","folioId":"GEKFSD-1-1","propertyId":"MUC","relatedEntityDescription":"Double room","relatedEntityId":"GEKFSD-1-1-TS-1","subjectId":"d4f55fe0-672c-43d9-839a-7d57489475df"}]}

Used by (response): [LogsFinanceFolioGet](../../ops/logs/LogsFinanceFolioGet.md)
