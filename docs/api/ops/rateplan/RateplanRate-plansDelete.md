# DELETE /rateplan/v1/rate-plans
RateplanRate-plansDelete | service: rateplan | tag: RatePlan | kind: destructive
Summary: Delete multiple rate plans
Use this call to delete multiple rate plans.
Auth: oauth2, any of scopes: rateplans.delete, setup.manage, admin | fine-grained permission: core.rate_plans.delete

## Parameters
- ratePlanIds (query, array<string>, req) - Comma separated list of rate plan IDs, at least one.

## Responses
204 Deletion of the rate plans was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: ratePlanIds <- [RateplanRate-plansGet](RateplanRate-plansGet.md), [RateplanRate-plansPost](RateplanRate-plansPost.md)
