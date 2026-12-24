# POST /finance/v1/accounts/aggregate-pairs-daily
FinanceAccountsAggregate-pairs-dailyPost | service: finance | tag: SubLedger | kind: write
Summary: Aggregates transactions pairs by date (business day) for all accounts and a given period.
Returns total amount credited from one account to another
Auth: oauth2, any of scopes: subledger.read, accounting.read, admin | fine-grained permission: core.subledger_aggregate.create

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
200 Success. -> [AccountingTransactionPairListModel](../../schemas/finance/AccountingTransactionPairListModel.md)
- accountTransactionPairs (array<[AccountingTransactionPairModel](../../schemas/finance/AccountingTransactionPairModel.md)>, req) - The list of aggregated transaction pairs
  - debitedAccount ([ExportAccountModel](../../schemas/finance/ExportAccountModel.md), req)
  - creditedAccount ([ExportAccountModel](../../schemas/finance/ExportAccountModel.md), req)
  - amount ([PreciseMonetaryValueModel](../../schemas/finance/PreciseMonetaryValueModel.md), req)
204 No transactions found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [AccountingTransactionPairListModel](../../schemas/finance/AccountingTransactionPairListModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
