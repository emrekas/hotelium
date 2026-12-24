# GET /rateplan/v1/rate-plans/{id}/rates/$count
RateplanRate-plansByIdRates$countGet | service: rateplan | tag: Rate | kind: read
Summary: Returns the number of rates for a specific rate plan within the specifed time range.
To be able to count rates for a corporate rate plan a client must additionaly have
the 'rateplans.read-corporate' scope.
Auth: oauth2, any of scopes: rates.read, rates.manage, admin | fine-grained permission: core.rates.read

## Parameters
- id (path, string, req) - The id of the rate plan.
- from (query, string, req) - The start of the time range to filter the rates by. All rates where the from date and time is equal or later than the specified date and optional time will be affected
- to (query, string, req) - The end of the time range to filter the rates by. All rates where the from date and time is earlier than the specified date and optional time will be affected

## Responses
200 Success -> [CountModel](../../schemas/rateplan/CountModel.md)
- count (integer(int64), req)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CountModel](../../schemas/rateplan/CountModel.md) ; also used by: CountModel: [RateplanRate-plans$countGet](RateplanRate-plans_countGet.md), [RateplanServices$countGet](RateplanServices_countGet.md) ; needs: id <- [RateplanRate-plansGet](RateplanRate-plansGet.md), [RateplanRate-plansPost](RateplanRate-plansPost.md)
