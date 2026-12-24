# account/AccountModel
type: object | 1 op

## Fields
- code (string, req) - The code for the account that can be shown in reports and table views
- name (string, req) [len 1..] - The name for the account, which usually should be the company name
- description (string, null) - The description for the account
- defaultLanguage (string, req) - The default language two-letter language code (ISO Alpha-2) for the account
- logoUrl (string, null) - The URL of the account logo
- location ([AddressModel](AddressModel.md))
- type (string, req) enum: Trial|Live|Suspended|Development - Type of the account
- additionallySupportedCountries (array<string>, null) - The list of supported countries allowed values: AD, AE, AL, AR, AU, AW, AZ, BG, BS, BW, CA, CR, CV, CY, CZ, EE, GR, HR, HU, ID, IE, IT, IS, JP, KP, LI, LT, LU, MA, MC, MG, MT, MX, MY, NG, NO, NZ, PF, PH, PL, PT, RE, RS, SA, SE, SI, SK, TW, US, ZA

Example: {"additionallySupportedCountries":["ES","FR"],"code":"DEMO","defaultLanguage":"en","description":"This is the demo account","location":{"addressLine1":"My Street 1","city":"MyCity","countryCode":"GB","postalCode":"12345"},"logoUrl":"logo.png","name":"Demo Account","type":"Trial"}

Used by (response): [AccountAccountsCurrentGet](../../ops/account/AccountAccountsCurrentGet.md)
