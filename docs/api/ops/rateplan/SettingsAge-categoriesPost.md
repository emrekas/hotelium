# POST /settings/v1/age-categories
SettingsAge-categoriesPost | service: rateplan | tag: AgeCategory | kind: write
Summary: Create an age category
Use this call to create a new age category. The age ranges for categories must not overlap each other and the
allowed values span from 0 to 17.
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.age_categories.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateAgeCategoryModel](../../schemas/rateplan/CreateAgeCategoryModel.md)
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the age category
- propertyId (string, req) - The id of the property for which the age category will be created
- name (map<string,string>, req) - The name for the age category
- minAge (integer(int32), req) [range 0..17] - The minimum age for the age category. The specified value is included in the age range
- maxAge (integer(int32), req) [range 0..17] - The maximum age for the age category. The specified value is included in the age range and the maximum value is 17

## Responses
201 Creation of the new age category was successful. -> [AgeCategoryCreatedModel](../../schemas/rateplan/AgeCategoryCreatedModel.md) [headers: Location]
- id (string, req) - The age category id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [AgeCategoryCreatedModel](../../schemas/rateplan/AgeCategoryCreatedModel.md), [CreateAgeCategoryModel](../../schemas/rateplan/CreateAgeCategoryModel.md) ; needs: body.propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md) ; feeds: [SettingsAge-categoriesByIdDelete](SettingsAge-categoriesByIdDelete.md), [SettingsAge-categoriesByIdGet](SettingsAge-categoriesByIdGet.md), [SettingsAge-categoriesByIdPatch](SettingsAge-categoriesByIdPatch.md)
