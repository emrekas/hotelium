# logs (4 ops)
Back: [index.md](../index.md) | Op files: `../ops/logs/<opId>.md` | Schemas: `../schemas/logs/<Name>.md`
Line: `METHOD /path - summary [operationId] -> ResponseSchema | kind | req: params | body: Schema (?=optional)`

### BookingLogs
GET /logs/v1/booking/reservation - Returns reservation change log entries sorted by the timestamp [LogsBookingReservationGet] -> ReservationChangeLogListModel | R
### FinanceLogs
GET /logs/v1/finance/folio - Returns folio change log entries sorted by the timestamp. [LogsFinanceFolioGet] -> FolioChangeLogListModel | R
GET /logs/v1/finance/night-audit - Returns the night audit logs. [LogsFinanceNight-auditGet] -> NightAuditLogListModel | R
GET /logs/v1/finance/transactions-export - Returns the audit log for all accounting exports that have been done. [LogsFinanceTransactions-exportGet] -> TransactionsExportLogListModel | R
