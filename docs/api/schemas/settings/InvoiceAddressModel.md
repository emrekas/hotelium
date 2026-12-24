# settings/InvoiceAddressModel
type: object | 1 op

## Fields
- addressLine1 (string, req) [len 1..]
- addressLine2 (string, null)
- postalCode (string, req) [len 1..]
- city (string, req) [len 1..]
- regionCode (string, null)
- countryCode (string, req)
- propertyId (string, req)

Example: {"addressLine1":"Marienplatz 1","city":"München","countryCode":"DE","postalCode":"80331","propertyId":"MUC","regionCode":"DE-BY"}

Nested in: [InvoiceAddressListModel](InvoiceAddressListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses settings/InvoiceAddressModel`
