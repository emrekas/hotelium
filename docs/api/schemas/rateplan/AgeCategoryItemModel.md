# rateplan/AgeCategoryItemModel
type: object | 1 op

## Fields
- id (string, req) - The age category id
- code (string, req) - The code for the age category
- propertyId (string, req) - The id of the property for which the age category will be created
- name (string, req) [len 1..] - The name for the age category
- minAge (integer(int32), req) - The minimum age for the age category. The specified value is included in the age range
- maxAge (integer(int32), req) - The maximum age for the age category. The specified value is included in the age range

Nested in: [AgeCategoryListModel](AgeCategoryListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/AgeCategoryItemModel`
