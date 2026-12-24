# GET /finance/v1/accounts/schema
FinanceAccountsSchemaGet | service: finance | tag: SubLedger | kind: read
Summary: Returns the chart of accounts of the subledger.
Returns the schema of subledger, split into global and guest ledger.
Auth: oauth2, any of scopes: subledger.read, accounting.read, admin | fine-grained permission: core.subledger_schema.read

## Parameters
- propertyId (query, string, req) - Filter account list by property ID
- depth (query, integer(int32), opt) [range 1..] - How many hierarchy levels to include (between 1 and 4, default is 1).
- includeArchived (query, boolean, opt) - If set to true, also includes archived accounts. If not set, or set to false, it only returns non-archived accounts
- accountingSchema (query, string, opt) enum: Simple|Extended - Allows to override the default accounting schema. Only specify this, when you know what you are doing.
- languageCode (query, string, opt) - The language for the the report. If not specified, language code from "Accept-Language" will be used.

## Responses
200 Success. -> [ChartOfAccountsModel](../../schemas/finance/ChartOfAccountsModel.md)
- globalAccounts (array<[SlimFinanceAccountModel](../../schemas/finance/SlimFinanceAccountModel.md)>, req) - The predefined list of global accounts of a property's subledger
  - accountNumber (string, req) [len 1..] - The account number. Unique identifier within one property.
  - name (string, req) [len 1..] - The name of the account.
  - type (string, req) enum: Revenues|Payments|Liabilities|Receivables|Vat|House|AccountsReceivable|CityTaxes|TransitoryItems|VatOnLiabilities|LossOfAccountsReceivable|SecondCityTax|GuestLevies - The type of account.
  - parentNumber (string, null) - Parent account number. Null for top-level accounts.
  - hasChildren (boolean, req) - Indicates whether this account has children / sub accounts or not.
  - isArchived (boolean, req) - Indicates whether this account is archived ot not.
  - vat ([VatItemModel](../../schemas/finance/VatItemModel.md))
  - subAccounts (array<[SlimFinanceAccountModel](../../schemas/finance/SlimFinanceAccountModel.md)>, null) - Sub accounts for this accounts. (circular)
- guestAccounts (array<[SlimFinanceAccountModel](../../schemas/finance/SlimFinanceAccountModel.md)>, req) - The predefined list of guest specific accounts of a property's subledger.
  - accountNumber (string, req) [len 1..] - The account number. Unique identifier within one property.
  - name (string, req) [len 1..] - The name of the account.
  - type (string, req) enum: Revenues|Payments|Liabilities|Receivables|Vat|House|AccountsReceivable|CityTaxes|TransitoryItems|VatOnLiabilities|LossOfAccountsReceivable|SecondCityTax|GuestLevies - The type of account.
  - parentNumber (string, null) - Parent account number. Null for top-level accounts.
  - hasChildren (boolean, req) - Indicates whether this account has children / sub accounts or not.
  - isArchived (boolean, req) - Indicates whether this account is archived ot not.
  - vat ([VatItemModel](../../schemas/finance/VatItemModel.md))
  - subAccounts (array<[SlimFinanceAccountModel](../../schemas/finance/SlimFinanceAccountModel.md)>, null) - Sub accounts for this accounts. (circular)
- externalAccounts (array<[SlimFinanceAccountModel](../../schemas/finance/SlimFinanceAccountModel.md)>, req) - The predefined list of external accounts of a property's subledger.
  - accountNumber (string, req) [len 1..] - The account number. Unique identifier within one property.
  - name (string, req) [len 1..] - The name of the account.
  - type (string, req) enum: Revenues|Payments|Liabilities|Receivables|Vat|House|AccountsReceivable|CityTaxes|TransitoryItems|VatOnLiabilities|LossOfAccountsReceivable|SecondCityTax|GuestLevies - The type of account.
  - parentNumber (string, null) - Parent account number. Null for top-level accounts.
  - hasChildren (boolean, req) - Indicates whether this account has children / sub accounts or not.
  - isArchived (boolean, req) - Indicates whether this account is archived ot not.
  - vat ([VatItemModel](../../schemas/finance/VatItemModel.md))
  - subAccounts (array<[SlimFinanceAccountModel](../../schemas/finance/SlimFinanceAccountModel.md)>, null) - Sub accounts for this accounts. (circular)
- bookingAccounts (array<[SlimFinanceAccountModel](../../schemas/finance/SlimFinanceAccountModel.md)>, req) - The predefined list of booking accounts of a property's subledger.
  - accountNumber (string, req) [len 1..] - The account number. Unique identifier within one property.
  - name (string, req) [len 1..] - The name of the account.
  - type (string, req) enum: Revenues|Payments|Liabilities|Receivables|Vat|House|AccountsReceivable|CityTaxes|TransitoryItems|VatOnLiabilities|LossOfAccountsReceivable|SecondCityTax|GuestLevies - The type of account.
  - parentNumber (string, null) - Parent account number. Null for top-level accounts.
  - hasChildren (boolean, req) - Indicates whether this account has children / sub accounts or not.
  - isArchived (boolean, req) - Indicates whether this account is archived ot not.
  - vat ([VatItemModel](../../schemas/finance/VatItemModel.md))
  - subAccounts (array<[SlimFinanceAccountModel](../../schemas/finance/SlimFinanceAccountModel.md)>, null) - Sub accounts for this accounts. (circular)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [ChartOfAccountsModel](../../schemas/finance/ChartOfAccountsModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
