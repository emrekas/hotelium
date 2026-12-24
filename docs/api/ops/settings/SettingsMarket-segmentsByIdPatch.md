# PATCH /settings/v1/market-segments/{id}
SettingsMarket-segmentsByIdPatch | service: settings | tag: MarketSegment | kind: write
Summary: Allows to modify market segment.
Here is the list of operations that are currently allowed:
- Replace name
- Add, replace and remove description
- Add, replace and remove propertyIds
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.market_segments.modify

## Parameters
- id (path, string, req) - The id of the market segment to be modified.

## Request body (required): array<[Operation](../../schemas/settings/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/settings/Operation.md) ; also used by: Operation: [SettingsCapture-policiesByIdPatch](SettingsCapture-policiesByIdPatch.md), [SettingsCity-taxByIdPatch](SettingsCity-taxByIdPatch.md), [SettingsFeaturesByPropertyIdPatch](SettingsFeaturesByPropertyIdPatch.md), [SettingsInvoice-addressPatch](SettingsInvoice-addressPatch.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch](SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch.md), +1 more ; needs: id <- [SettingsMarket-segmentsGet](SettingsMarket-segmentsGet.md), [SettingsMarket-segmentsPost](SettingsMarket-segmentsPost.md)
