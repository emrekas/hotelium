# finance/FinanceAccountModel
type: object | 1 op

## Fields
- accountNumber (string, req) [len 1..] - The account number. Unique identifier within one property.
- name (string, req) [len 1..] - The name of the account.
- type (string, req) enum: Revenues|Payments|Liabilities|Receivables|Vat|House|AccountsReceivable|CityTaxes|TransitoryItems|VatOnLiabilities|LossOfAccountsReceivable|SecondCityTax|GuestLevies - The type of account.
- hasChildren (boolean, req) - Indicates whether this account has children / sub accounts or not. The children can be retrieved via GET /accounts and querying by parent.
- parentNumber (string, null) - Parent account number. Null for top-level accounts.
- isArchived (boolean, req) - Indicates whether this account is archived ot not.
- transactions (array<[AccountingTransactionModel](AccountingTransactionModel.md)>, null) - All transactions / bookings involving this account.

Used by (response): [FinanceAccountsByNumberGet](../../ops/finance/FinanceAccountsByNumberGet.md)
