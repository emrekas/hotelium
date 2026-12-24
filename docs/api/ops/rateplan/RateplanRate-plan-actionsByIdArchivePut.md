# PUT /rateplan/v1/rate-plan-actions/{id}/archive
RateplanRate-plan-actionsByIdArchivePut | service: rateplan | tag: RatePlanActions | kind: destructive
Summary: Archive a rate plan
Archive the specific rate plan.
This action makes rate plan unavailable for all operations and cannot be undone.
Auth: oauth2, any of scopes: setup.manage, admin | fine-grained permission: core.rate_plans.archive

## Parameters
- id (path, string, req) - Id of the rate plan that should be archived.

## Responses
204 Confirmation of the operation was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [RateplanRate-plansGet](RateplanRate-plansGet.md), [RateplanRate-plansPost](RateplanRate-plansPost.md)
