# GET /rateplan/v1/rate-plans/{id}/rates
RateplanRate-plansByIdRatesGet | service: rateplan | tag: Rate | kind: read
Summary: Returns a list of rates.
Returns all rates for a specific rate plan within the specified time range. If a rate has not
been initialized, it will still be returned, but anything besides the from and to values will be empty.
The time range of a rate is defined by the time slice definition of the rate plan.
Time ranges with no initialized rates will not be available for sell.
To be able to read rates for a corporate rate plan a client must additionally have
the 'rateplans.read-corporate' scope.
Auth: oauth2, any of scopes: rates.read, rates.manage, admin | fine-grained permission: core.rates.read

## Parameters
- id (path, string, req) - The id of the rate plan.
- from (query, string, req) - The start of the time range to filter the rates by. All rates where the from date and time is equal or later than the specified date and optional time will be affected
- to (query, string, req) - The end of the time range to filter the rates by. All rates where the from date and time is earlier than the specified date and optional time will be affected
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Return all rates for a rate plan. -> [RateListModel](../../schemas/rateplan/RateListModel.md)
- rates (array<[RateItemModel](../../schemas/rateplan/RateItemModel.md)>, req) - List of rates
  - from (string(date-time), req) - Date and time the rate begins
  - to (string(date-time), req) - Date and time the rate ends
  - price ([MonetaryValueModel](../../schemas/rateplan/MonetaryValueModel.md))
  - includedServicesPrice ([MonetaryValueModel](../../schemas/rateplan/MonetaryValueModel.md))
  - calculatedPrices (array<[CalculatedRateModel](../../schemas/rateplan/CalculatedRateModel.md)>, null) - A list of prices for occupancies 2 or higher. Only set, if the rate plan defines surcharges for different occupancies
  - restrictions ([RateRestrictionsModel](../../schemas/rateplan/RateRestrictionsModel.md))
- count (integer(int64), req) - Total count of items
204 There are no rates found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [RateListModel](../../schemas/rateplan/RateListModel.md) ; needs: id <- [RateplanRate-plansGet](RateplanRate-plansGet.md), [RateplanRate-plansPost](RateplanRate-plansPost.md)
