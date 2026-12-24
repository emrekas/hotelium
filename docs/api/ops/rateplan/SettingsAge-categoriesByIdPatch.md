# PATCH /settings/v1/age-categories/{id}
SettingsAge-categoriesByIdPatch | service: rateplan | tag: AgeCategory | kind: write
Summary: Allows to modify properties of an age category
Here is the list of operations that are currently allowed:
- Replace name, minimum age and maximum age
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.age_categories.modify

## Parameters
- id (path, string, req) - The id of the age category to be modified.

## Request body (required): array<[Operation](../../schemas/rateplan/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/rateplan/Operation.md) ; also used by: Operation: [RateplanCancellation-policiesByIdPatch](RateplanCancellation-policiesByIdPatch.md), [RateplanCompaniesByIdPatch](RateplanCompaniesByIdPatch.md), [RateplanNo-show-policiesByIdPatch](RateplanNo-show-policiesByIdPatch.md), [RateplanRate-plansPatch](RateplanRate-plansPatch.md), [RateplanRatesPatch](RateplanRatesPatch.md), +1 more ; needs: id <- [SettingsAge-categoriesGet](SettingsAge-categoriesGet.md), [SettingsAge-categoriesPost](SettingsAge-categoriesPost.md)
