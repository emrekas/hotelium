# GET /finance/v1/global-accounts
FinanceGlobal-accountsGet | service: finance | tag: SubLedger | kind: read
Summary: Returns a list of global accounts.
Returns a list of accounts in one property, having the same global account as parent.
Auth: oauth2, any of scopes: subledger.read, accounting.read, admin | fine-grained permission: core.subledger_global_accounts.read

## Parameters
- propertyId (query, string, req) - Filter account list by property ID
- parent (query, string, req) - Filter account list by the parent account's number.
- includeArchived (query, boolean, opt) - If set to true, also includes archived accounts. If not set, or set to false, it only returns non-archived accounts
- accountingSchema (query, string, opt) enum: Simple|Extended - Allows to override the default accounting schema
- languageCode (query, string, opt) - The language for the the report
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Success. -> [FinanceAccountListModel](../../schemas/finance/FinanceAccountListModel.md)
- accounts (array<[SlimFinanceAccountModel](../../schemas/finance/SlimFinanceAccountModel.md)>, req) - List of accounts in a property, having one specific parent.
  - accountNumber (string, req) [len 1..] - The account number. Unique identifier within one property.
  - name (string, req) [len 1..] - The name of the account.
  - type (string, req) enum: Revenues|Payments|Liabilities|Receivables|Vat|House|AccountsReceivable|CityTaxes|TransitoryItems|VatOnLiabilities|LossOfAccountsReceivable|SecondCityTax|GuestLevies - The type of account.
  - parentNumber (string, null) - Parent account number. Null for top-level accounts.
  - hasChildren (boolean, req) - Indicates whether this account has children / sub accounts or not.
  - isArchived (boolean, req) - Indicates whether this account is archived ot not.
  - vat ([VatItemModel](../../schemas/finance/VatItemModel.md))
  - subAccounts (array<[SlimFinanceAccountModel](../../schemas/finance/SlimFinanceAccountModel.md)>, null) - Sub accounts for this accounts. (circular)
- count (integer(int64), req) - Total count of items
204 No accounts found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [FinanceAccountListModel](../../schemas/finance/FinanceAccountListModel.md) ; also used by: FinanceAccountListModel: [FinanceAccountsChild-accountsGet](FinanceAccountsChild-accountsGet.md), [FinanceExternal-accountsGet](FinanceExternal-accountsGet.md), [FinanceGuest-accountsGet](FinanceGuest-accountsGet.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
