# GET /settings/v1/sub-accounts
SettingsSub-accountsGet | service: settings | tag: CustomSubAccounts | kind: read
Summary: Returns a list of all sub-accounts.
Returns a list of all sub-accounts.
Auth: oauth2, any of scopes: subledger.read, setup.read, setup.manage, admin | fine-grained permission: core.sub_accounts.read

## Parameters
- propertyId (query, string, req) - ID of the property
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Success. -> [CustomSubAccountsListModel](../../schemas/settings/CustomSubAccountsListModel.md)
- subAccounts (array<[CustomSubAccountModel](../../schemas/settings/CustomSubAccountModel.md)>, req) - List of sub-accounts.
  - id (string, req) - The ID of the sub-account
  - propertyId (string, req) - ID of the property
  - code (string, req) [len 1..] - Code of the sub-account.
  - name (string, req) [len 1..] - Name of the sub-account
  - type (string, req) enum: Other|Accommodation|FoodAndBeverages - Service type of the sub-account
- count (integer(int64), req) - Total count of items
204 No sub-accounts found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CustomSubAccountsListModel](../../schemas/settings/CustomSubAccountsListModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
