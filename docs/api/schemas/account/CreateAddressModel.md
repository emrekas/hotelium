# account/CreateAddressModel
type: object | 2 ops

## Fields
- addressLine1 (string, req) [len 1..]
- addressLine2 (string, null)
- postalCode (string, req) [len 1..]
- city (string, req) [len 1..]
- regionCode (string, null) [len 2..6] - The ISO 3166-2 code
- countryCode (string, req) [len 2..2] - The country code, in ISO 3166-1 alpha-2 code

Nested in: [CreateAccountModel](CreateAccountModel.md), [ReplaceAccountModel](ReplaceAccountModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses account/CreateAddressModel`
