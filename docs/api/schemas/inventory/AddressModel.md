# inventory/AddressModel
type: object | 2 ops

## Fields
- addressLine1 (string, req) [len 1..]
- addressLine2 (string, null)
- postalCode (string, req) [len 1..]
- city (string, req) [len 1..]
- regionCode (string, null)
- countryCode (string, req)

Nested in: [PropertyItemModel](PropertyItemModel.md), [PropertyModel](PropertyModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses inventory/AddressModel`
