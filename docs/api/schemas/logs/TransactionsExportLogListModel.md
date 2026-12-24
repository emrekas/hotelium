# logs/TransactionsExportLogListModel
type: object | 1 op

## Fields
- logEntries (array<[TransactionsExportLogItemModel](TransactionsExportLogItemModel.md)>, req) - List of the log entries.
- count (integer(int64), req) - Total count of items

Example: {"count":2,"logEntries":[{"clientId":"app-apaleo","created":"2026-11-17T12:23:38.2913551+01:00","periodEnd":"2026-11-17T12:23:38.2913551+01:00","periodStart":"2026-11-17T12:23:38.2913551+01:00","propertyId":"MUC","subjectId":"d4f55fe0-672c-43d9-839a-7d57489475df","type":"AggregatePairs"}]}

Used by (response): [LogsFinanceTransactions-exportGet](../../ops/logs/LogsFinanceTransactions-exportGet.md)
