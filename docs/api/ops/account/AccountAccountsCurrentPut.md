# PUT /account/v1/accounts/current
AccountAccountsCurrentPut | service: account | tag: Account | kind: write
Summary: Replaces an existing account.
Completely replaces an account with the new definition passed in. The old data will be lost.
Auth: oauth2, any of scopes: account.manage, admin | fine-grained permission: core.current_account.modify

## Request body (required): [ReplaceAccountModel](../../schemas/account/ReplaceAccountModel.md)
- name (string, req) [len 1..] - The name for the account, which usually should be the company name
- description (string, null) - The description for the account
- logoUrl (string, null) - The URL of the account logo
- location ([CreateAddressModel](../../schemas/account/CreateAddressModel.md))
  - addressLine1 (string, req) [len 1..]
  - addressLine2 (string, null)
  - postalCode (string, req) [len 1..]
  - city (string, req) [len 1..]
  - regionCode (string, null) [len 2..6] - The ISO 3166-2 code
  - countryCode (string, req) [len 2..2] - The country code, in ISO 3166-1 alpha-2 code
- additionallySupportedCountries (array<string>, null) - The list of supported countries

## Responses
204 The account has been replaced.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [ReplaceAccountModel](../../schemas/account/ReplaceAccountModel.md)
