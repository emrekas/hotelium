# GET /settings/v1/age-categories/{id}
SettingsAge-categoriesByIdGet | service: rateplan | tag: AgeCategory | kind: read
Summary: Get an age category
Get an age category by id.
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.age_categories.read

## Parameters
- id (path, string, req) - The id of the age category.
- languages (query, array<string>, opt) - 'all' or comma separated list of two-letter language codes (ISO Alpha-2)

## Responses
200 Return all the age category data. -> [AgeCategoryModel](../../schemas/rateplan/AgeCategoryModel.md)
- id (string, req) - The age category id
- code (string, req) - The code for the age category
- propertyId (string, req) - The id of the property for which the age category will be created
- name (map<string,string>, req) - The name for the age category
- minAge (integer(int32), req) - The minimum age for the age category. The specified value is included in the age range
- maxAge (integer(int32), req) - The maximum age for the age category. The specified value is included in the age range

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [AgeCategoryModel](../../schemas/rateplan/AgeCategoryModel.md) ; needs: id <- [SettingsAge-categoriesGet](SettingsAge-categoriesGet.md), [SettingsAge-categoriesPost](SettingsAge-categoriesPost.md)
