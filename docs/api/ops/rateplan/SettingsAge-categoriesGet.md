# GET /settings/v1/age-categories
SettingsAge-categoriesGet | service: rateplan | tag: AgeCategory | kind: read
Summary: Get an age category list
Get the list of age categories.
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.age_categories.read

## Parameters
- propertyId (query, string, req) - Return age categories for the specific property

## Responses
200 Return all age categories. -> [AgeCategoryListModel](../../schemas/rateplan/AgeCategoryListModel.md)
- ageCategories (array<[AgeCategoryItemModel](../../schemas/rateplan/AgeCategoryItemModel.md)>, req) - List of age categories
  - id (string, req) - The age category id
  - code (string, req) - The code for the age category
  - propertyId (string, req) - The id of the property for which the age category will be created
  - name (string, req) [len 1..] - The name for the age category
  - minAge (integer(int32), req) - The minimum age for the age category. The specified value is included in the age range
  - maxAge (integer(int32), req) - The maximum age for the age category. The specified value is included in the age range
- count (integer(int64), req) - Total count of items
204 Could not find any age categories.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [AgeCategoryListModel](../../schemas/rateplan/AgeCategoryListModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md) ; feeds: [SettingsAge-categoriesByIdDelete](SettingsAge-categoriesByIdDelete.md), [SettingsAge-categoriesByIdGet](SettingsAge-categoriesByIdGet.md), [SettingsAge-categoriesByIdPatch](SettingsAge-categoriesByIdPatch.md)
