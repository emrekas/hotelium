# HEAD /rateplan/v1/rate-plans/{id}
RateplanRate-plansByIdHead | service: rateplan | tag: RatePlan | kind: read
Summary: Check if a rate plan exists
Check if a rate plan exists by id.
To be able to check if a corporate rate plan exists
a client must additionaly have 'rateplans.read-corporate' scope assigned.
Auth: oauth2, any of scopes: rateplans.read, setup.read, setup.manage, admin | fine-grained permission: core.rate_plans.read

## Parameters
- id (path, string, req) - The id of the rate plan.

## Responses
200 The rate plan exists.

## Errors
standard: 400 401 403 404 499 500 503 (see ../../errors.md)

Related: needs: id <- [RateplanRate-plansGet](RateplanRate-plansGet.md), [RateplanRate-plansPost](RateplanRate-plansPost.md)
