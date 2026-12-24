# rateplan/RateListModel
type: object | 1 op

## Fields
- rates (array<[RateItemModel](RateItemModel.md)>, req) - List of rates
- count (integer(int64), req) - Total count of items

Example: {"count":0,"rates":[{"calculatedPrices":[{"adults":2,"price":{"amount":133,"currency":"EUR"}}],"from":"2026-11-17T17:00:00+01:00","price":{"amount":123,"currency":"EUR"},"restrictions":{"closed":false,"closedOnArrival":true,"closedOnDeparture":true,"maxLengthOfStay":30,"minLengthOfStay":2},"to":"2026-11-18T11:00:00+01:00"}]}

Used by (response): [RateplanRate-plansByIdRatesGet](../../ops/rateplan/RateplanRate-plansByIdRatesGet.md)
