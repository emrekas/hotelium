# PUT /account/v1/account-actions/current/suspend
AccountAccount-actionsCurrentSuspendPut | service: account | tag: AccountActions | kind: destructive
Summary: Suspend the account.
Suspends the current account.
This changes the account type to 'Suspended'.
Auth: oauth2, any of scopes: account.manage, admin | fine-grained permission: core.current_account.suspend

## Responses
204 Suspension of the account was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: (none)
