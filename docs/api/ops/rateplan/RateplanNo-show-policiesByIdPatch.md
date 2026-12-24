# PATCH /rateplan/v1/no-show-policies/{id}
RateplanNo-show-policiesByIdPatch | service: rateplan | tag: NoShowPolicy | kind: write
Summary: Allows to modify properties of a no-show policy
Here is the list of operations that are currently allowed:
- Replace name and description
- Replace the fee details: fixed and percent values
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.no_show_policies.modify

## Parameters
- id (path, string, req) - The id of the no-show policy to be modified.

## Request body (required): array<[Operation](../../schemas/rateplan/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/rateplan/Operation.md) ; also used by: Operation: [RateplanCancellation-policiesByIdPatch](RateplanCancellation-policiesByIdPatch.md), [RateplanCompaniesByIdPatch](RateplanCompaniesByIdPatch.md), [RateplanRate-plansPatch](RateplanRate-plansPatch.md), [RateplanRatesPatch](RateplanRatesPatch.md), [RateplanServicesByIdPatch](RateplanServicesByIdPatch.md), +1 more ; needs: id <- [RateplanNo-show-policiesGet](RateplanNo-show-policiesGet.md), [RateplanNo-show-policiesPost](RateplanNo-show-policiesPost.md)
