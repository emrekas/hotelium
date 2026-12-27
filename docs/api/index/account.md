# account (6 ops)
Back: [index.md](../index.md) | Op files: `../ops/account/<opId>.md` | Schemas: `../schemas/account/<Name>.md`
Line: `METHOD /path - summary [operationId] -> ResponseSchema | kind | req: params | body: Schema (?=optional)`

### Account
GET /account/v1/accounts - Returns all accounts. [AccountAccountsGet] -> AccountListModel | R
POST /account/v1/accounts - Creates an account with an admin user. [AccountAccountsPost] -> AccountCreatedModel | W | body: CreateAccountModel
GET /account/v1/accounts/current - Returns the current account. [AccountAccountsCurrentGet] -> AccountModel | R
PUT /account/v1/accounts/current - Replaces an existing account. [AccountAccountsCurrentPut] -> 204 | W | body: ReplaceAccountModel
### AccountActions
PUT /account/v1/account-actions/current/set-live - Move the account to live. [AccountAccount-actionsCurrentSet-livePut] -> 204 | W
PUT /account/v1/account-actions/current/suspend - Suspend the account. [AccountAccount-actionsCurrentSuspendPut] -> 204 | D
