# DELETE /settings/v1/age-categories/{id}
SettingsAge-categoriesByIdDelete | service: rateplan | tag: AgeCategory | kind: destructive
Summary: Delete an age category
Use this call to delete an age category. You can only delete an age category if it is not already used in a rate
plan to define age specific prices.
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.age_categories.delete

## Parameters
- id (path, string, req) - The id of the age category.

## Responses
204 Deletion of the age category was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [SettingsAge-categoriesGet](SettingsAge-categoriesGet.md), [SettingsAge-categoriesPost](SettingsAge-categoriesPost.md)
