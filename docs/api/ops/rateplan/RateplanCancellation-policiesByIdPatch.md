# PATCH /rateplan/v1/cancellation-policies/{id}
RateplanCancellation-policiesByIdPatch | service: rateplan | tag: CancellationPolicy | kind: write
Summary: Allows to modify properties of a cancellation policy
Here is the list of operations that are currently allowed:
- Replace name and description
- Replace the period from reference
- Replace the reference
- Replace the fee details: fixed and percent values
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.cancellation_policies.modify

## Parameters
- id (path, string, req) - The id of the cancellation policy to be modified.

## Request body (required): array<[Operation](../../schemas/rateplan/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/rateplan/Operation.md) ; also used by: Operation: [RateplanCompaniesByIdPatch](RateplanCompaniesByIdPatch.md), [RateplanNo-show-policiesByIdPatch](RateplanNo-show-policiesByIdPatch.md), [RateplanRate-plansPatch](RateplanRate-plansPatch.md), [RateplanRatesPatch](RateplanRatesPatch.md), [RateplanServicesByIdPatch](RateplanServicesByIdPatch.md), +1 more ; needs: id <- [RateplanCancellation-policiesGet](RateplanCancellation-policiesGet.md), [RateplanCancellation-policiesPost](RateplanCancellation-policiesPost.md)
