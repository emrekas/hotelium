# DELETE /rateplan/v1/rate-plans/{id}
RateplanRate-plansByIdDelete | service: rateplan | tag: RatePlan | kind: destructive
Summary: Delete a rate plan
Use this call to delete a rate plan.
Auth: oauth2, any of scopes: rateplans.delete, setup.manage, admin | fine-grained permission: core.rate_plans.delete

## Parameters
- id (path, string, req) - The id of the rate plan.

## Responses
204 Deletion of the rate plan was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [RateplanRate-plansGet](RateplanRate-plansGet.md), [RateplanRate-plansPost](RateplanRate-plansPost.md)
