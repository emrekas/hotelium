# POST /account/v1/accounts
AccountAccountsPost | service: account | tag: Account | kind: write
Summary: Creates an account with an admin user.
Use this call to create a new account.
Auth: oauth2, any of scopes: account.create | fine-grained permission: core.accounts.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateAccountModel](../../schemas/account/CreateAccountModel.md)
- code (string, null) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the account that can be shown in reports and table views. If not set, random one will be generated
- name (string, req) [len 1..] - The name for the account, which usually should be the company name
- description (string, null) - The description for the account
- defaultLanguage (string, req) [len 2..2] - The default language code for the account
- logoUrl (string, null) - The URL of the account logo
- type (string, req) enum: Trial|Live|Suspended|Development - Set the type of the account
- location ([CreateAddressModel](../../schemas/account/CreateAddressModel.md))
  - addressLine1 (string, req) [len 1..]
  - addressLine2 (string, null)
  - postalCode (string, req) [len 1..]
  - city (string, req) [len 1..]
  - regionCode (string, null) [len 2..6] - The ISO 3166-2 code
  - countryCode (string, req) [len 2..2] - The country code, in ISO 3166-1 alpha-2 code

## Responses
201 Creation of the new account was successful. -> [AccountCreatedModel](../../schemas/account/AccountCreatedModel.md) [headers: Location]
- code (string, req) - Account code

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [AccountCreatedModel](../../schemas/account/AccountCreatedModel.md), [CreateAccountModel](../../schemas/account/CreateAccountModel.md)
