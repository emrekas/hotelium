# rateplan/AddressModel
type: object | 1 op

## Fields
- addressLine1 (string, req) [len 1..]
- addressLine2 (string, null)
- postalCode (string, req) [len 1..]
- city (string, req) [len 1..]
- regionCode (string, null)
- countryCode (string, req)

Nested in: [CreateCompanyModel](CreateCompanyModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/AddressModel`
