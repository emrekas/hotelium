# booking/PersonAddressModel
type: object | 12 ops

## Fields
- addressLine1 (string, null)
- addressLine2 (string, null)
- postalCode (string, null)
- city (string, null)
- regionCode (string, null) - ISO 3166-2 region code including the country prefix (e.g. US-CA, DE-BY).
- countryCode (string, null)

Nested in: [BookerModel](BookerModel.md), [GuestModel](GuestModel.md)
Reaches 12 operation(s) through nesting; run `tools/spec uses booking/PersonAddressModel`
