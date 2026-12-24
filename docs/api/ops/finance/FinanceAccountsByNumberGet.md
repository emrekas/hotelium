# GET /finance/v1/accounts/{number}
FinanceAccountsByNumberGet | service: finance | tag: SubLedger | kind: read
Summary: Returns one account.
Returns one account, as specified by its number and the property.
Auth: oauth2, any of scopes: subledger.read, accounting.read, admin | fine-grained permission: core.subledger_accounts.read

## Parameters
- number (path, string, req) - The account number
- propertyId (query, string, req) - Specifies the property the account is in.
- transactionLimit (query, integer(int32), opt) [range 0..100] - Limit how many transactions should be included in the view (between 0 and 50, defaults to 0).
- includeArchived (query, boolean, opt) - If set to true, also includes archived accounts. If not set, or set to false, it only returns non-archived accounts
- accountingSchema (query, string, opt) enum: Simple|Extended - Allows to override the default accounting schema. Only specify this, when you know what you are doing.
- languageCode (query, string, opt) - The language for the the report

## Responses
200 Success. -> [FinanceAccountModel](../../schemas/finance/FinanceAccountModel.md)
- accountNumber (string, req) [len 1..] - The account number. Unique identifier within one property.
- name (string, req) [len 1..] - The name of the account.
- type (string, req) enum: Revenues|Payments|Liabilities|Receivables|Vat|House|AccountsReceivable|CityTaxes|TransitoryItems|VatOnLiabilities|LossOfAccountsReceivable|SecondCityTax|GuestLevies - The type of account.
- hasChildren (boolean, req) - Indicates whether this account has children / sub accounts or not. The children can be retrieved via GET /accounts and querying by parent.
- parentNumber (string, null) - Parent account number. Null for top-level accounts.
- isArchived (boolean, req) - Indicates whether this account is archived ot not.
- transactions (array<[AccountingTransactionModel](../../schemas/finance/AccountingTransactionModel.md)>, null) - All transactions / bookings involving this account.
  - timestamp (string(date-time), req) - Timestamp with time zone information, when the booking was done
  - date (string(date), req) - The business date when the booking was done
  - debitedAccount ([ExportAccountModel](../../schemas/finance/ExportAccountModel.md), req)
  - creditedAccount ([ExportAccountModel](../../schemas/finance/ExportAccountModel.md), req)
  - command (string, req) enum: PostCharge|PostPayment|MoveLineItem|PostPrepayment|PostToAccountsReceivables|PostPrepaymentVat|PostToLossOfAccountsReceivables|System - The type of business transaction which triggered the booking
  - amount ([PreciseMonetaryValueModel](../../schemas/finance/PreciseMonetaryValueModel.md), req)
  - receipt ([ReceiptModel](../../schemas/finance/ReceiptModel.md))
  - entryNumber (string, req) [len 1..] - All transactions having the same number form one booking
  - reference (string, req) - The reference for the transactions, reservation id for guest folios, folio id for external folios, property code for the house folio
  - referenceType (string, req) enum: House|Guest|External|Booking - Does this transaction belong to a reservation, a house or an external folio
  - entryGroupNumber (string, req) [len 1..] - All transactions triggered by the same business transaction share one group number

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [FinanceAccountModel](../../schemas/finance/FinanceAccountModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
