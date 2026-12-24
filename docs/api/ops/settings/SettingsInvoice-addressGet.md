# GET /settings/v1/invoice-address
SettingsInvoice-addressGet | service: settings | tag: InvoiceAddress | kind: read
Summary: Get invoice addresses
Get the list of all invoice addresses.
Auth: oauth2, any of scopes: admin, setup.read, setup.manage, settings.read, settings.manage | fine-grained permission: core.invoice_addresses.read

## Parameters
- propertyIds (query, array<string>, opt)

## Responses
200 Success. -> [InvoiceAddressListModel](../../schemas/settings/InvoiceAddressListModel.md)
- addresses (array<[InvoiceAddressModel](../../schemas/settings/InvoiceAddressModel.md)>, req) - List of invoice addresses
  - addressLine1 (string, req) [len 1..]
  - addressLine2 (string, null)
  - postalCode (string, req) [len 1..]
  - city (string, req) [len 1..]
  - regionCode (string, null)
  - countryCode (string, req)
  - propertyId (string, req)
- count (integer(int64), req) - Total count of items
204 No content.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [InvoiceAddressListModel](../../schemas/settings/InvoiceAddressListModel.md)
