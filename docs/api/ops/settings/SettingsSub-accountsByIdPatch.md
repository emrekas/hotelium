# PATCH /settings/v1/sub-accounts/{id}
SettingsSub-accountsByIdPatch | service: settings | tag: CustomSubAccounts | kind: write
Summary: Allows to modify the name of the sub-account.
Allows to modify the name of the sub-account.
Auth: oauth2, any of scopes: subledger.manage, setup.manage, admin | fine-grained permission: core.sub_accounts.modify

## Parameters
- id (path, string, req) - The ID of the sub-account.

## Request body (required): array<[Operation](../../schemas/settings/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 The sub-account was successfully modified.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/settings/Operation.md) ; also used by: Operation: [SettingsCapture-policiesByIdPatch](SettingsCapture-policiesByIdPatch.md), [SettingsCity-taxByIdPatch](SettingsCity-taxByIdPatch.md), [SettingsFeaturesByPropertyIdPatch](SettingsFeaturesByPropertyIdPatch.md), [SettingsInvoice-addressPatch](SettingsInvoice-addressPatch.md), [SettingsMarket-segmentsByIdPatch](SettingsMarket-segmentsByIdPatch.md), +1 more ; needs: id <- [FinanceFoliosGet](../finance/FinanceFoliosGet.md), [RateplanRate-plansGet](../rateplan/RateplanRate-plansGet.md), [RateplanServicesGet](../rateplan/RateplanServicesGet.md)
