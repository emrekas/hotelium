# POST /finance/v1/accounts/export-daily
FinanceAccountsExport-dailyPost | service: finance | tag: SubLedger | kind: write
Summary: Returns transactions filtered by date (business day) for a property for a given period.
Returns the raw transaction data for a given property and time period.
Stores an entry in the export audit log.
Auth: oauth2, any of scopes: transactions.export, accounting.read, admin | fine-grained permission: core.subledger_export.create

## Parameters
- propertyId (query, string, req) - Specifies the property transactions will be aggregated for.
- from (query, string(date), req) - The inclusive start date of the interval
- to (query, string(date), req) - The exclusive end date of the interval
- reference (query, string, opt) - Filter transactions by reference (reservation id/external folio id/property id for house folio).
- accountNumber (query, string, opt) - Filter transactions by account number
- accountType (query, string, opt) enum: Revenues|Payments|Liabilities|Receivables|Vat|House|AccountsReceivable|CityTaxes|TransitoryItems|VatOnLiabilities|LossOfAccountsReceivable|SecondCityTax|GuestLevies - Filter transactions by type
- accountingSchema (query, string, opt) enum: Simple|Extended - Allows to override the default accounting schema. Only specify this, when you know what you are doing.
- languageCode (query, string, opt) - The language for the the report (2-letter ISO code)
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Responses
200 Success. -> [AccountingTransactionListModel](../../schemas/finance/AccountingTransactionListModel.md)
- transactions (array<[AccountingTransactionModel](../../schemas/finance/AccountingTransactionModel.md)>, req) - The list of transactions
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
204 No transactions found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [AccountingTransactionListModel](../../schemas/finance/AccountingTransactionListModel.md) ; also used by: AccountingTransactionListModel: [FinanceAccountsExportPost](FinanceAccountsExportPost.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
