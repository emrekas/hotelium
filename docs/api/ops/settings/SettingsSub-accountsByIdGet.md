# GET /settings/v1/sub-accounts/{id}
SettingsSub-accountsByIdGet | service: settings | tag: CustomSubAccounts | kind: read
Summary: Returns one sub-account.
Get a sub-account by ID.
Auth: oauth2, any of scopes: subledger.read, setup.read, setup.manage, admin | fine-grained permission: core.sub_accounts.read

## Parameters
- id (path, string, req) - The ID of the sub-account.

## Responses
200 Success. -> [CustomSubAccountModel](../../schemas/settings/CustomSubAccountModel.md)
- id (string, req) - The ID of the sub-account
- propertyId (string, req) - ID of the property
- code (string, req) [len 1..] - Code of the sub-account.
- name (string, req) [len 1..] - Name of the sub-account
- type (string, req) enum: Other|Accommodation|FoodAndBeverages - Service type of the sub-account

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CustomSubAccountModel](../../schemas/settings/CustomSubAccountModel.md) ; needs: id <- [FinanceFoliosGet](../finance/FinanceFoliosGet.md), [RateplanRate-plansGet](../rateplan/RateplanRate-plansGet.md), [RateplanServicesGet](../rateplan/RateplanServicesGet.md)
