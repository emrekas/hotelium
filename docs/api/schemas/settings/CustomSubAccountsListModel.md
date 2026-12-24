# settings/CustomSubAccountsListModel
type: object | 1 op

## Fields
- subAccounts (array<[CustomSubAccountModel](CustomSubAccountModel.md)>, req) - List of sub-accounts.
- count (integer(int64), req) - Total count of items

Example: {"count":1,"subAccounts":[{"code":"Tea","id":"MUC-TEA","name":"Finest green tea","propertyId":"MUC","type":"FoodAndBeverages"}]}

Used by (response): [SettingsSub-accountsGet](../../ops/settings/SettingsSub-accountsGet.md)
