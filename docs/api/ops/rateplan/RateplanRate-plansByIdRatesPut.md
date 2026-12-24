# PUT /rateplan/v1/rate-plans/{id}/rates
RateplanRate-plansByIdRatesPut | service: rateplan | tag: Rate | kind: write
Summary: Initializes and changes the rates for the rate plan.
All rates specified in the request will be initialized, or overwritten if they already exist.
Make sure that the from and to date and time in the rates match the time slice definition of the rate plan.
The easiest way to achieve this is calling the GET /rate-plans/{id}/rates for the time range you want to update
and then resend the payload with the set prices and restrictions.
Auth: oauth2, any of scopes: rates.manage, admin | fine-grained permission: core.rates.modify

## Parameters
- id (path, string, req) - The id of the rate plan.

## Request body (required): [ReplaceRateListModel](../../schemas/rateplan/ReplaceRateListModel.md)
- rates (array<[ReplaceRateModel](../../schemas/rateplan/ReplaceRateModel.md)>, req) - List of rates
  - from (string(date-time), req) - Date and time the rate begins
  - to (string(date-time), req) - Date and time the rate ends
  - price ([MonetaryValueModel](../../schemas/rateplan/MonetaryValueModel.md))
  - restrictions ([RateRestrictionsModel](../../schemas/rateplan/RateRestrictionsModel.md))

## Responses
204 Replace the rates was successful.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [ReplaceRateListModel](../../schemas/rateplan/ReplaceRateListModel.md) ; needs: id <- [RateplanRate-plansGet](RateplanRate-plansGet.md), [RateplanRate-plansPost](RateplanRate-plansPost.md)
