# PATCH /settings/v1/features/{propertyId}
SettingsFeaturesByPropertyIdPatch | service: settings | tag: FeatureSettings | kind: write
Summary: Allows to modify feature settings
Here is the list of operations that are currently allowed:
- Replace areCustomRevenueSubAccountsEnabled flag
- Replace performAccountingForOpenInvoiceActions flag
- Replace showRecipientForEachLineItemOnTheInvoice flag
- Replace addCityTaxOnReservationCreation flag
- Replace maxAmountForMinimalInvoices value
- Replace invoiceNumberPattern value
- Replace advanceInvoiceNumberPattern value
Auth: oauth2, any of scopes: features.toggle, setup.manage, admin | fine-grained permission: core.features.modify

## Parameters
- propertyId (path, string, req) - The ID of the property you want to toggle features for.

## Request body (required): array<[Operation](../../schemas/settings/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/settings/Operation.md) ; also used by: Operation: [SettingsCapture-policiesByIdPatch](SettingsCapture-policiesByIdPatch.md), [SettingsCity-taxByIdPatch](SettingsCity-taxByIdPatch.md), [SettingsInvoice-addressPatch](SettingsInvoice-addressPatch.md), [SettingsMarket-segmentsByIdPatch](SettingsMarket-segmentsByIdPatch.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch](SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch.md), +1 more ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
