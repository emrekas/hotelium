# finance/ReceiptModel
type: object | 4 ops

## Fields
- type (string) enum: Custom|Reservation|Invoice|PspReference - The type of receipt.
- number (string, req) [len 1..] - The receipt number.

Nested in: [AccountingTransactionModel](AccountingTransactionModel.md), [ExportGrossTransactionItemModel](ExportGrossTransactionItemModel.md)
Reaches 4 operation(s) through nesting; run `tools/spec uses finance/ReceiptModel`
