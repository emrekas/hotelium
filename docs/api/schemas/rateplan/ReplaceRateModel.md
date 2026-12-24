# rateplan/ReplaceRateModel
type: object | 1 op

## Fields
- from (string(date-time), req) - Date and time the rate begins
- to (string(date-time), req) - Date and time the rate ends
- price ([MonetaryValueModel](MonetaryValueModel.md))
- restrictions ([RateRestrictionsModel](RateRestrictionsModel.md))

Example: {"from":"2026-11-17T17:00:00+01:00","price":{"amount":123.5,"currency":"EUR"},"restrictions":{"closed":false,"closedOnArrival":true,"closedOnDeparture":true,"maxLengthOfStay":30,"minLengthOfStay":1},"to":"2026-11-18T11:00:00+01:00"}

Nested in: [ReplaceRateListModel](ReplaceRateListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/ReplaceRateModel`
