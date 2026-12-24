# rateplan/ReplaceRateListModel
type: object | 1 op

## Fields
- rates (array<[ReplaceRateModel](ReplaceRateModel.md)>, req) - List of rates

Example: {"rates":[{"from":"2026-11-17T17:00:00+01:00","price":{"amount":123.5,"currency":"EUR"},"restrictions":{"closed":false,"closedOnArrival":true,"closedOnDeparture":true,"maxLengthOfStay":30,"minLengthOfStay":1},"to":"2026-11-18T11:00:00+01:00"}]}

Used by (request): [RateplanRate-plansByIdRatesPut](../../ops/rateplan/RateplanRate-plansByIdRatesPut.md)
