# GET /account/v1/accounts
AccountAccountsGet | service: account | tag: Account | kind: read
Summary: Returns all accounts.
Get the list of accounts.
Auth: oauth2, any of scopes: accounts.read | fine-grained permission: core.accounts.read

## Parameters
- accountCodes (query, array<string>, opt) - Filter result by requested codes

## Responses
200 Return all accounts. -> [AccountListModel](../../schemas/account/AccountListModel.md)
- accounts (array<[AccountItemModel](../../schemas/account/AccountItemModel.md)>, req) - List of accounts
  - code (string, req) - The code for the account that can be shown in reports and table views
  - name (string, req) [len 1..] - The name for the account, which usually should be the company name
  - description (string, null) - The description for the account
  - type (string, req) enum: Trial|Live|Suspended|Development - Type of the account
- count (integer(int64), req) - Total count of items
204 There are no accounts found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [AccountListModel](../../schemas/account/AccountListModel.md)
