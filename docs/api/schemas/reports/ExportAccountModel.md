# reports/ExportAccountModel
type: object | 1 op

## Fields
- name (string, req) [len 1..] - The account name
- number (string, req) [len 1..] - The account number
- parentNumber (string, null) - The number of the parent account
- type (string, req) enum: Revenues|Payments|Liabilities|Receivables|Vat|House|AccountsReceivable|CityTaxes|TransitoryItems|VatOnLiabilities|LossOfAccountsReceivable|SecondCityTax|GuestLevies - The account type

Nested in: [RevenuesReportItemModel](RevenuesReportItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses reports/ExportAccountModel`
