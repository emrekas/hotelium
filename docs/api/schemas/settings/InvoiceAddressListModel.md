# settings/InvoiceAddressListModel
type: object | 1 op

## Fields
- addresses (array<[InvoiceAddressModel](InvoiceAddressModel.md)>, req) - List of invoice addresses
- count (integer(int64), req) - Total count of items

Example: {"addresses":[{"addressLine1":"Marienplatz 1","city":"München","countryCode":"DE","postalCode":"80331","propertyId":"MUC","regionCode":"DE-BY"}],"count":1}

Used by (response): [SettingsInvoice-addressGet](../../ops/settings/SettingsInvoice-addressGet.md)
