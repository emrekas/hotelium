# rateplan/AgeCategoryListModel
type: object | 1 op

## Fields
- ageCategories (array<[AgeCategoryItemModel](AgeCategoryItemModel.md)>, req) - List of age categories
- count (integer(int64), req) - Total count of items

Example: {"ageCategories":[{"code":"BABY","id":"MUC-BABY","maxAge":1,"minAge":0,"name":"Baby","propertyId":"MUC"},{"code":"CHILD","id":"MUC-CHILD","maxAge":12,"minAge":2,"name":"Child","propertyId":"PROP ID"}],"count":2}

Used by (response): [SettingsAge-categoriesGet](../../ops/rateplan/SettingsAge-categoriesGet.md)
