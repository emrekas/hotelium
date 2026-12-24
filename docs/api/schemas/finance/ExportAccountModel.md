# finance/ExportAccountModel
type: object | 7 ops

## Fields
- name (string, req) [len 1..] - The account name
- number (string, req) [len 1..] - The account number
- parentNumber (string, null) - The number of the parent account
- type (string, req) enum: Revenues|Payments|Liabilities|Receivables|Vat|House|AccountsReceivable|CityTaxes|TransitoryItems|VatOnLiabilities|LossOfAccountsReceivable|SecondCityTax|GuestLevies - The account type

Nested in: [AccountingTransactionModel](AccountingTransactionModel.md), [AccountingTransactionPairModel](AccountingTransactionPairModel.md), [AggregateTransactionItemModel](AggregateTransactionItemModel.md), [ExportGrossTransactionItemModel](ExportGrossTransactionItemModel.md)
Reaches 7 operation(s) through nesting; run `tools/spec uses finance/ExportAccountModel`
