# account/AccountListModel
type: object | 1 op

## Fields
- accounts (array<[AccountItemModel](AccountItemModel.md)>, req) - List of accounts
- count (integer(int64), req) - Total count of items

Example: {"accounts":[{"code":"DEMO","description":"This is the demo account","name":"Demo Account","type":"Trial"}],"count":0}

Used by (response): [AccountAccountsGet](../../ops/account/AccountAccountsGet.md)
