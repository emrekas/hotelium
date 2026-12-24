# account/ReplaceAccountModel
type: object | 1 op
With this request you can modify an account

## Fields
- name (string, req) [len 1..] - The name for the account, which usually should be the company name
- description (string, null) - The description for the account
- logoUrl (string, null) - The URL of the account logo
- location ([CreateAddressModel](CreateAddressModel.md))
- additionallySupportedCountries (array<string>, null) - The list of supported countries

Example: {"description":"This is the demo account","location":{"addressLine1":"My Street 1","city":"MyCity","countryCode":"GB","postalCode":"12345"},"logoUrl":"logo.png","name":"Demo Account"}

Used by (request): [AccountAccountsCurrentPut](../../ops/account/AccountAccountsCurrentPut.md)
