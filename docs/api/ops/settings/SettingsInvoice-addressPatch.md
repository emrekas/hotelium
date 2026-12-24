# PATCH /settings/v1/invoice-address
SettingsInvoice-addressPatch | service: settings | tag: InvoiceAddress | kind: write
Summary: Change fields in the invoice address of one or more properties.
Here is the list of operations that are currently allowed:
- Replace AddressLine1
- Add, replace or delete AddressLine2
- Replace PostalCode
- Replace City
- Replace CountryCode
Auth: oauth2, any of scopes: admin, setup.manage, settings.manage | fine-grained permission: core.invoice_addresses.modify

## Parameters
- propertyIds (query, array<string>, req)

## Request body (required): array<[Operation](../../schemas/settings/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 No content.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/settings/Operation.md) ; also used by: Operation: [SettingsCapture-policiesByIdPatch](SettingsCapture-policiesByIdPatch.md), [SettingsCity-taxByIdPatch](SettingsCity-taxByIdPatch.md), [SettingsFeaturesByPropertyIdPatch](SettingsFeaturesByPropertyIdPatch.md), [SettingsMarket-segmentsByIdPatch](SettingsMarket-segmentsByIdPatch.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch](SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch.md), +1 more ; needs: propertyIds <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
