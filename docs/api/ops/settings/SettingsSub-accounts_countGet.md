# GET /settings/v1/sub-accounts/$count
SettingsSub-accounts$countGet | service: settings | tag: CustomSubAccounts | kind: read
Summary: Returns number of sub-accounts.
Returns number of sub-account.
Auth: oauth2, any of scopes: subledger.read, setup.read, setup.manage, admin | fine-grained permission: core.sub_accounts.read

## Parameters
- propertyId (query, string, req) - ID of the property

## Responses
200 Success. -> [CountModel](../../schemas/settings/CountModel.md)
- count (integer(int64), req)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CountModel](../../schemas/settings/CountModel.md) ; also used by: CountModel: [SettingsMarket-segments$countGet](SettingsMarket-segments_countGet.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
