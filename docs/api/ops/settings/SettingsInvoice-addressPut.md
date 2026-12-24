# PUT /settings/v1/invoice-address
SettingsInvoice-addressPut | service: settings | tag: InvoiceAddress | kind: write
Summary: Create or update invoice addresses for one or more properties.
If the address does not exist for one of the specified properties, it is created. If it exists, it is completely replaced.
Auth: oauth2, any of scopes: admin, setup.manage, settings.manage | fine-grained permission: core.invoice_addresses.create, core.invoice_addresses.modify

## Parameters
- propertyIds (query, array<string>, req)

## Request body (required): [InvoiceAddressCreateOrReplaceModel](../../schemas/settings/InvoiceAddressCreateOrReplaceModel.md)
- addressLine1 (string, req) [len 1..]
- addressLine2 (string, null)
- postalCode (string, req) [len 1..]
- city (string, req) [len 1..]
- regionCode (string, null)
- countryCode (string, req)

## Responses
204 No content.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [InvoiceAddressCreateOrReplaceModel](../../schemas/settings/InvoiceAddressCreateOrReplaceModel.md) ; needs: propertyIds <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
