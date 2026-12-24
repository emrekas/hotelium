# settings/CustomSubAccountModel
type: object | 2 ops

## Fields
- id (string, req) - The ID of the sub-account
- propertyId (string, req) - ID of the property
- code (string, req) [len 1..] - Code of the sub-account.
- name (string, req) [len 1..] - Name of the sub-account
- type (string, req) enum: Other|Accommodation|FoodAndBeverages - Service type of the sub-account

Example: {"code":"Tea","id":"MUC-TEA","name":"Finest green tea","propertyId":"MUC","type":"FoodAndBeverages"}

Used by (response): [SettingsSub-accountsByIdGet](../../ops/settings/SettingsSub-accountsByIdGet.md)
Nested in: [CustomSubAccountsListModel](CustomSubAccountsListModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses settings/CustomSubAccountModel`
