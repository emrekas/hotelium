# finance/SlimFinanceAccountModel
type: object | 5 ops

## Fields
- accountNumber (string, req) [len 1..] - The account number. Unique identifier within one property.
- name (string, req) [len 1..] - The name of the account.
- type (string, req) enum: Revenues|Payments|Liabilities|Receivables|Vat|House|AccountsReceivable|CityTaxes|TransitoryItems|VatOnLiabilities|LossOfAccountsReceivable|SecondCityTax|GuestLevies - The type of account.
- parentNumber (string, null) - Parent account number. Null for top-level accounts.
- hasChildren (boolean, req) - Indicates whether this account has children / sub accounts or not.
- isArchived (boolean, req) - Indicates whether this account is archived ot not.
- vat ([VatItemModel](VatItemModel.md))
- subAccounts (array<[SlimFinanceAccountModel](SlimFinanceAccountModel.md)>, null) - Sub accounts for this accounts. (circular)

Example: {"accountNumber":"1000","hasChildren":true,"isArchived":false,"name":"Other Revenues","parentNumber":"5000","subAccounts":[{"accountNumber":"1000","hasChildren":false,"isArchived":true,"name":"Other Revenues (7%)","parentNumber":"RevenueOther","type":"Revenues"}],"type":"Revenues"}

Nested in: [ChartOfAccountsModel](ChartOfAccountsModel.md), [FinanceAccountListModel](FinanceAccountListModel.md)
Reaches 5 operation(s) through nesting; run `tools/spec uses finance/SlimFinanceAccountModel`
