# PUT /account/v1/account-actions/current/set-live
AccountAccount-actionsCurrentSet-livePut | service: account | tag: AccountActions | kind: write
Summary: Move the account to live.
Move the current account to live.
This changes the account type to 'Live'.
Auth: oauth2, any of scopes: account.manage, admin | fine-grained permission: core.current_account.set_live

## Responses
204 Moving account to live was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: (none)
