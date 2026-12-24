# DELETE /settings/v1/sub-accounts/{id}
SettingsSub-accountsByIdDelete | service: settings | tag: CustomSubAccounts | kind: destructive
Summary: Delete a custom sub-account
Use this call to delete a custom sub-accounts.
When you delete a custom sub-account, the corresponding accounting accounts are either archived (if there are some transactions posted),
or deleted (if no transactions were posted).
Auth: oauth2, any of scopes: subledger.manage, setup.manage, admin | fine-grained permission: core.sub_accounts.delete

## Parameters
- id (path, string, req) - The ID of the sub-accounts.

## Responses
204 Deletion of the sub-account was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [FinanceFoliosGet](../finance/FinanceFoliosGet.md), [RateplanRate-plansGet](../rateplan/RateplanRate-plansGet.md), [RateplanServicesGet](../rateplan/RateplanServicesGet.md)
