# PATCH /rateplan/v1/rate-plans/{id}/rates
RateplanRate-plansByIdRatesPatch | service: rateplan | tag: Rate | kind: write
Summary: Allows to patch multiple rates of a single rate plan.
Note that the specified PATCH operations are applied to each and every rate for the specified time ranges.
Here is the list of operations that are currently allowed:
- Add, replace and remove Price
- Add, replace and remove Restrictions
Derived rate plans can only have restrictions patched. Requests that include price operations are rejected because prices are inherited from the base rate plan.
Auth: oauth2, any of scopes: rates.manage, admin | fine-grained permission: core.rates.modify

## Parameters
- id (path, string, req) - The id of the rate plan.

## Request body (required): [RatesPatchRequestModel](../../schemas/rateplan/RatesPatchRequestModel.md)
- rates (array<[RatePatchModel](../../schemas/rateplan/RatePatchModel.md)>, null)
  - from (string, req) - The start of the time range to filter the rates by. All rates where the from date and time is equal or later than the specified date and optional time will be affected
  - to (string, req) - The end of the time range to filter the rates by. All rates where the from date and time is earlier than the specified date and optional time will be affected
  - weekDays (array<string>, null) enum: Monday|Tuesday|Wednesday|Thursday|Friday|Saturday|Sunday - The weekdays that will be patched. If not specified, all weekdays will be patched.
  - operations (array<[Operation](../../schemas/rateplan/Operation.md)>)

## Responses
204 Replace the rates was successful.

## Errors
standard: 400 401 403 415 422 499 500 503 (see ../../errors.md)
custom: 404 No rates found to replace.

Related: schemas: [RatesPatchRequestModel](../../schemas/rateplan/RatesPatchRequestModel.md) ; needs: id <- [RateplanRate-plansGet](RateplanRate-plansGet.md), [RateplanRate-plansPost](RateplanRate-plansPost.md)
