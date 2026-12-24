# finance/AggregateTransactionItemModel
type: object | 2 ops

## Fields
- account ([ExportAccountModel](ExportAccountModel.md), req)
- creditedAmount ([PreciseMonetaryValueModel](PreciseMonetaryValueModel.md), req)
- debitedAmount ([PreciseMonetaryValueModel](PreciseMonetaryValueModel.md), req)
- balance ([PreciseMonetaryValueModel](PreciseMonetaryValueModel.md), req)

Nested in: [AggregateTransactionListModel](AggregateTransactionListModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/AggregateTransactionItemModel`
