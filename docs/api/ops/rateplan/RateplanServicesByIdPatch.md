# PATCH /rateplan/v1/services/{id}
RateplanServicesByIdPatch | service: rateplan | tag: Service | kind: write
Summary: Modify a service.
Here is the list of operations that are currently allowed:
- Replace Name
- Replace Description
- Replace DefaultGrossPrice
- Replace PricingUnit
- Replace PostNextDay
- Replace Availability
- Add/Replace/Remove/Update AccountingConfigs
- Replace ChannelCodes
- Replace AgeCategoryId
Auth: oauth2, any of scopes: services.manage, setup.manage, admin | fine-grained permission: core.services.modify

## Parameters
- id (path, string, req) - The id of the service.

## Request body (required): array<[Operation](../../schemas/rateplan/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 The service was successfully modified.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/rateplan/Operation.md) ; also used by: Operation: [RateplanCancellation-policiesByIdPatch](RateplanCancellation-policiesByIdPatch.md), [RateplanCompaniesByIdPatch](RateplanCompaniesByIdPatch.md), [RateplanNo-show-policiesByIdPatch](RateplanNo-show-policiesByIdPatch.md), [RateplanRate-plansPatch](RateplanRate-plansPatch.md), [RateplanRatesPatch](RateplanRatesPatch.md), +1 more ; needs: id <- [RateplanServicesGet](RateplanServicesGet.md), [RateplanServicesPost](RateplanServicesPost.md)
