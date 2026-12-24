# HEAD /settings/v1/sub-accounts/{id}
SettingsSub-accountsByIdHead | service: settings | tag: CustomSubAccounts | kind: read
Summary: Check if the sub-account exists.
Check if the sub-account exists.
Auth: oauth2, any of scopes: subledger.read, setup.read, setup.manage, admin | fine-grained permission: core.sub_accounts.read

## Parameters
- id (path, string, req) - The ID of the sub-account.

## Responses
200 The sub-account exists.

## Errors
standard: 400 401 403 404 499 500 503 (see ../../errors.md)

Related: needs: id <- [FinanceFoliosGet](../finance/FinanceFoliosGet.md), [RateplanRate-plansGet](../rateplan/RateplanRate-plansGet.md), [RateplanServicesGet](../rateplan/RateplanServicesGet.md)
