# settings/InvoiceAddressCreateOrReplaceModel
type: object | 1 op

## Fields
- addressLine1 (string, req) [len 1..]
- addressLine2 (string, null)
- postalCode (string, req) [len 1..]
- city (string, req) [len 1..]
- regionCode (string, null)
- countryCode (string, req)

Example: {"addressLine1":"Marienplatz 1","city":"München","countryCode":"DE","postalCode":"80331","regionCode":"DE-BY"}

Used by (request): [SettingsInvoice-addressPut](../../ops/settings/SettingsInvoice-addressPut.md)
