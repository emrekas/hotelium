# POST /finance/v1/accounts/aggregate-daily
FinanceAccountsAggregate-dailyPost | service: finance | tag: SubLedger | kind: write
Summary: Aggregates transactions by date (business day) for all accounts and a given period.
Returns credited and debited amounts aggregated by transactions' date (business day) for all accounts and a given period.
Stores an entry in the export audit log.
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
200 Success. -> [AggregateTransactionListModel](../../schemas/finance/AggregateTransactionListModel.md)
- aggregations (array<[AggregateTransactionItemModel](../../schemas/finance/AggregateTransactionItemModel.md)>, req) - Aggregated data for the main accounts.
  - account ([ExportAccountModel](../../schemas/finance/ExportAccountModel.md), req)
  - creditedAmount ([PreciseMonetaryValueModel](../../schemas/finance/PreciseMonetaryValueModel.md), req)
  - debitedAmount ([PreciseMonetaryValueModel](../../schemas/finance/PreciseMonetaryValueModel.md), req)
  - balance ([PreciseMonetaryValueModel](../../schemas/finance/PreciseMonetaryValueModel.md), req)
- total ([AggregatesTotalModel](../../schemas/finance/AggregatesTotalModel.md), req)
  - creditedAmount ([PreciseMonetaryValueModel](../../schemas/finance/PreciseMonetaryValueModel.md), req)
  - debitedAmount ([PreciseMonetaryValueModel](../../schemas/finance/PreciseMonetaryValueModel.md), req)
  - balance ([PreciseMonetaryValueModel](../../schemas/finance/PreciseMonetaryValueModel.md), req)
204 No transactions found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [AggregateTransactionListModel](../../schemas/finance/AggregateTransactionListModel.md) ; also used by: AggregateTransactionListModel: [FinanceAccountsAggregatePost](FinanceAccountsAggregatePost.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
