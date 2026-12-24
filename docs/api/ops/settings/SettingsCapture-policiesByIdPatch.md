# PATCH /settings/v1/capture-policies/{id}
SettingsCapture-policiesByIdPatch | service: settings | tag: CapturePolicies | kind: write
Summary: Allows to modify properties of a capture policy.
Here is the list of operations that are currently allowed:
- Replace captureNoShowFee flag
- Replace captureCancellationFee flag
- Replace capturePrepayment flag
- Replace PostOtaBankTransferOnCheckOut flag
- Replace capturePayment configuration
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.capture_policies.modify

## Parameters
- id (path, string, req) - The id of the capture policy to be modified.

## Request body (required): array<[Operation](../../schemas/settings/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/settings/Operation.md) ; also used by: Operation: [SettingsCity-taxByIdPatch](SettingsCity-taxByIdPatch.md), [SettingsFeaturesByPropertyIdPatch](SettingsFeaturesByPropertyIdPatch.md), [SettingsInvoice-addressPatch](SettingsInvoice-addressPatch.md), [SettingsMarket-segmentsByIdPatch](SettingsMarket-segmentsByIdPatch.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch](SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch.md), +1 more ; needs: id <- [SettingsCapture-policiesGet](SettingsCapture-policiesGet.md)
