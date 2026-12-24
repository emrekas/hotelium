# rateplan/CreateAgeCategoryModel
type: object | 1 op

## Fields
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the age category
- propertyId (string, req) - The id of the property for which the age category will be created
- name (map<string,string>, req) - The name for the age category
- minAge (integer(int32), req) [range 0..17] - The minimum age for the age category. The specified value is included in the age range
- maxAge (integer(int32), req) [range 0..17] - The maximum age for the age category. The specified value is included in the age range and the maximum value is 17

Example: {"code":"BABY","maxAge":2,"minAge":0,"name":{"de":"Kind","en":"Baby"},"propertyId":"MUC"}

Used by (request): [SettingsAge-categoriesPost](../../ops/rateplan/SettingsAge-categoriesPost.md)
