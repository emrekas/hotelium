# rateplan/RatesPatchRequestModel
type: object | 1 op

## Fields
- rates (array<[RatePatchModel](RatePatchModel.md)>, null)

Example: {"rates":[{"from":"2026-11-17","operations":[{"op":"replace","path":"/price","value":{"amount":25,"currency":"EUR"}},{"op":"replace","path":"restrictions/closedOnArrival","value":true}],"to":"2026-11-18","weekDays":["Monday","Wednesday"]}]}

Used by (request): [RateplanRate-plansByIdRatesPatch](../../ops/rateplan/RateplanRate-plansByIdRatesPatch.md)
