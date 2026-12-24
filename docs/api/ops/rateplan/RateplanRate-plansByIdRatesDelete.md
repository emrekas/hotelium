# DELETE /rateplan/v1/rate-plans/{id}/rates
RateplanRate-plansByIdRatesDelete | service: rateplan | tag: Rate | kind: destructive
Summary: Deletes the rates for the rate plan
Deletes all rates in the specifed time range.
Auth: oauth2, any of scopes: rates.delete, rates.manage, admin | fine-grained permission: core.rates.delete

## Parameters
- id (path, string, req) - The id of the rate plan.
- from (query, string, req) - The start of the time range to filter the rates by. All rates where the from date and time is equal or later than the specified date and optional time will be affected
- to (query, string, req) - The end of the time range to filter the rates by. All rates where the from date and time is earlier than the specified date and optional time will be affected

## Responses
204 Delete of the rates was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [RateplanRate-plansGet](RateplanRate-plansGet.md), [RateplanRate-plansPost](RateplanRate-plansPost.md)
