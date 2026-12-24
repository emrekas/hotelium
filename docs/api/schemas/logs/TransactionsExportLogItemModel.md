# logs/TransactionsExportLogItemModel
type: object | 1 op

## Fields
- periodStart (string(date-time), req) - Export params - period start
- periodEnd (string(date-time), req) - Export params - period end
- type (string, req) enum: Raw|Aggregate|AggregatePairs - Export params - export type
- clientId (string, null) - The ID of the client that triggered this event
- propertyId (string, req) - The ID of the property
- created (string(date-time), req) - Date and time when the operation has been executed
- subjectId (string, null) - The ID of the user that triggered this event

Nested in: [TransactionsExportLogListModel](TransactionsExportLogListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses logs/TransactionsExportLogItemModel`
