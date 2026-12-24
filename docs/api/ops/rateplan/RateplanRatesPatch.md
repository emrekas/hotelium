# PATCH /rateplan/v1/rates
RateplanRatesPatch | service: rateplan | tag: Rate | kind: write
Summary: Allows to patch the rates of multiple rate plans.
Note that the specified PATCH operations are applied to each and every rate for the specified time range.
Here is the list of operations that are currently allowed:
- Add, replace and remove Price
- Add, replace and remove Restrictions
Auth: oauth2, any of scopes: rates.manage, admin | fine-grained permission: core.rates.modify

## Parameters
- ratePlanIds (query, array<string>, req) - Filter rates for patching by rate plan ids
- from (query, string, req) - The start of the time range to filter the rates by. All rates where the from date and time is equal or later than the specified date and optional time will be affected
- to (query, string, req) - The end of the time range to filter the rates by. All rates where the from date and time is earlier than the specified date and optional time will be affected
- weekDays (query, array<string>, opt) enum: Monday|Tuesday|Wednesday|Thursday|Friday|Saturday|Sunday - The weekdays that will be patched. If not specified, all weekdays will be patched.

## Request body (required): array<[Operation](../../schemas/rateplan/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Rate plans were successfully modified.

## Errors
standard: 400 401 403 415 422 499 500 503 (see ../../errors.md)
custom: 404 No rates found to replace.

Related: schemas: [Operation](../../schemas/rateplan/Operation.md) ; also used by: Operation: [RateplanCancellation-policiesByIdPatch](RateplanCancellation-policiesByIdPatch.md), [RateplanCompaniesByIdPatch](RateplanCompaniesByIdPatch.md), [RateplanNo-show-policiesByIdPatch](RateplanNo-show-policiesByIdPatch.md), [RateplanRate-plansPatch](RateplanRate-plansPatch.md), [RateplanServicesByIdPatch](RateplanServicesByIdPatch.md), +1 more ; needs: ratePlanIds <- [RateplanRate-plansGet](RateplanRate-plansGet.md), [RateplanRate-plansPost](RateplanRate-plansPost.md)
