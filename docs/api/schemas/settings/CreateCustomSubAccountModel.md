# settings/CreateCustomSubAccountModel
type: object | 1 op

## Fields
- propertyId (string, req) - ID of the property
- code (string, req) [pattern ^[a-zA-Z0-9]+$] - Code of the sub-account. Has to be unique per property, and must not be one of the reserved codes: - Unspecified - System - Normal - Reduced - VeryReduced - Special - Null - Without
- name (string, req) [len 1..] - Name of the sub-account
- type (string, req) enum: Other|Accommodation|FoodAndBeverages - Service type of the sub-account

Example: {"code":"TEA","name":"Finest green tea","propertyId":"MUC","type":"FoodAndBeverages"}

Used by (request): [SettingsSub-accountsPost](../../ops/settings/SettingsSub-accountsPost.md)
