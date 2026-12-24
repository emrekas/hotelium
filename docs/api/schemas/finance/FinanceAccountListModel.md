# finance/FinanceAccountListModel
type: object | 4 ops

## Fields
- accounts (array<[SlimFinanceAccountModel](SlimFinanceAccountModel.md)>, req) - List of accounts in a property, having one specific parent.
- count (integer(int64), req) - Total count of items

Example: {"accounts":[{"accountNumber":"1100","hasChildren":true,"isArchived":false,"name":"Credit Card Payment","type":"Payments"},{"accountNumber":"1100","hasChildren":false,"isArchived":true,"name":"Bank Transfer","type":"Payments"}],"count":0}

Used by (response): [FinanceAccountsChild-accountsGet](../../ops/finance/FinanceAccountsChild-accountsGet.md), [FinanceExternal-accountsGet](../../ops/finance/FinanceExternal-accountsGet.md), [FinanceGlobal-accountsGet](../../ops/finance/FinanceGlobal-accountsGet.md), [FinanceGuest-accountsGet](../../ops/finance/FinanceGuest-accountsGet.md)
