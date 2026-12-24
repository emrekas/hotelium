# rateplan/AgeCategoryModel
type: object | 1 op

## Fields
- id (string, req) - The age category id
- code (string, req) - The code for the age category
- propertyId (string, req) - The id of the property for which the age category will be created
- name (map<string,string>, req) - The name for the age category
- minAge (integer(int32), req) - The minimum age for the age category. The specified value is included in the age range
- maxAge (integer(int32), req) - The maximum age for the age category. The specified value is included in the age range

Example: {"code":"BABY","id":"MUC-BABY","maxAge":1,"minAge":0,"name":{"en":"Baby"},"propertyId":"MUC"}

Used by (response): [SettingsAge-categoriesByIdGet](../../ops/rateplan/SettingsAge-categoriesByIdGet.md)
