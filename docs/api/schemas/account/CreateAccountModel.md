# account/CreateAccountModel
type: object | 1 op

## Fields
- code (string, null) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the account that can be shown in reports and table views. If not set, random one will be generated
- name (string, req) [len 1..] - The name for the account, which usually should be the company name
- description (string, null) - The description for the account
- defaultLanguage (string, req) [len 2..2] - The default language code for the account
- logoUrl (string, null) - The URL of the account logo
- type (string, req) enum: Trial|Live|Suspended|Development - Set the type of the account
- location ([CreateAddressModel](CreateAddressModel.md))

Example: {"code":"DEMO","defaultLanguage":"en","description":"This is the demo account","location":{"addressLine1":"My Street 1","city":"MyCity","countryCode":"GB","postalCode":"12345"},"logoUrl":"logo.png","name":"Demo Account","type":"Trial"}

Used by (request): [AccountAccountsPost](../../ops/account/AccountAccountsPost.md)
