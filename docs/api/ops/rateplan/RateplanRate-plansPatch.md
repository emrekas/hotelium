# PATCH /rateplan/v1/rate-plans
RateplanRate-plansPatch | service: rateplan | tag: RatePlan | kind: write
Summary: Allows to patch one or more rate plans
Here is the list of operations that are currently allowed:
- Replace Name
- Replace Description
- Replace MinGuaranteeType
- Replace PriceCalculationMode
- Replace CancellationPolicy
- Replace NoShowPolicy
- Replace ChannelCodes
- Replace Companies
- Add, replace and remove PromoCode
- Add, replace and remove Restrictions
- Add, replace and remove BookingPeriods
- Add, replace and remove IsSubjectToCityTax
- Add, replace and remove PricingRule
- Add, replace and remove Surcharges
- Add, replace and remove AgeCategories
- Add, replace and remove IncludedServices
- Add/Replace/Remove/Update AccountingConfigs
- Add, replace and remove MarketSegment/Id
Auth: oauth2, any of scopes: setup.manage, admin | fine-grained permission: core.rate_plans.modify

## Parameters
- ratePlanIds (query, array<string>, req) - Comma separated list of rate plan IDs, at least one.

## Request body (required): array<[Operation](../../schemas/rateplan/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Rate plans were successfully modified.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/rateplan/Operation.md) ; also used by: Operation: [RateplanCancellation-policiesByIdPatch](RateplanCancellation-policiesByIdPatch.md), [RateplanCompaniesByIdPatch](RateplanCompaniesByIdPatch.md), [RateplanNo-show-policiesByIdPatch](RateplanNo-show-policiesByIdPatch.md), [RateplanRatesPatch](RateplanRatesPatch.md), [RateplanServicesByIdPatch](RateplanServicesByIdPatch.md), +1 more ; needs: ratePlanIds <- [RateplanRate-plansGet](RateplanRate-plansGet.md), [RateplanRate-plansPost](RateplanRate-plansPost.md)
