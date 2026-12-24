# GET /account/v1/accounts/current
AccountAccountsCurrentGet | service: account | tag: Account | kind: read
Summary: Returns the current account.
Retrieves information about the current account.
Auth: oauth2, any authenticated client (no scope required) | fine-grained permission: core.current_account.read

## Responses
200 Success. -> [AccountModel](../../schemas/account/AccountModel.md)
- code (string, req) - The code for the account that can be shown in reports and table views
- name (string, req) [len 1..] - The name for the account, which usually should be the company name
- description (string, null) - The description for the account
- defaultLanguage (string, req) - The default language two-letter language code (ISO Alpha-2) for the account
- logoUrl (string, null) - The URL of the account logo
- location ([AddressModel](../../schemas/account/AddressModel.md))
  - addressLine1 (string, req) [len 1..]
  - addressLine2 (string, null)
  - postalCode (string, req) [len 1..]
  - city (string, req) [len 1..]
  - regionCode (string, null)
  - countryCode (string, req)
- type (string, req) enum: Trial|Live|Suspended|Development - Type of the account
- additionallySupportedCountries (array<string>, null) - The list of supported countries allowed values: AD, AE, AL, AR, AU, AW, AZ, BG, BS, BW, CA, CR, CV, CY, CZ, EE, GR, HR, HU, ID, IE, IT, IS, JP, KP, LI, LT, LU, MA, MC, MG, MT, MX, MY, NG, NO, NZ, PF, PH, PL, PT, RE, RS, SA, SE, SI, SK, TW, US, ZA

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [AccountModel](../../schemas/account/AccountModel.md)
