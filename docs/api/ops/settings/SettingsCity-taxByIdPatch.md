# PATCH /settings/v1/city-tax/{id}
SettingsCity-taxByIdPatch | service: settings | tag: CityTax | kind: write
Summary: Allows to modify city tax
Here is the list of operations that are currently allowed:
- Replace name and description
- Replace type
- Replace taxHandlingType
- Replace value
- Replace limit
- Replace, add, or remove subcategories
- Replace, add, or remove pricingRules
- Replace vatType
- Replace priority
- Replace includeCityTaxInRateAmount
- Replace, add, or remove ignoredFor
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.city_taxes.modify

## Parameters
- id (path, string, req) - The id of the city tax to be modified.

## Request body (required): array<[Operation](../../schemas/settings/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/settings/Operation.md) ; also used by: Operation: [SettingsCapture-policiesByIdPatch](SettingsCapture-policiesByIdPatch.md), [SettingsFeaturesByPropertyIdPatch](SettingsFeaturesByPropertyIdPatch.md), [SettingsInvoice-addressPatch](SettingsInvoice-addressPatch.md), [SettingsMarket-segmentsByIdPatch](SettingsMarket-segmentsByIdPatch.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch](SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch.md), +1 more ; needs: id <- [SettingsCity-taxGet](SettingsCity-taxGet.md), [SettingsCity-taxPost](SettingsCity-taxPost.md)
