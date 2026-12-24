# rateplan/RatePatchModel
type: object | 1 op

## Fields
- from (string, req) - The start of the time range to filter the rates by. All rates where the from date and time is equal or later than the specified date and optional time will be affected
- to (string, req) - The end of the time range to filter the rates by. All rates where the from date and time is earlier than the specified date and optional time will be affected
- weekDays (array<string>, null) enum: Monday|Tuesday|Wednesday|Thursday|Friday|Saturday|Sunday - The weekdays that will be patched. If not specified, all weekdays will be patched.
- operations (array<[Operation](Operation.md)>)

Nested in: [RatesPatchRequestModel](RatesPatchRequestModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/RatePatchModel`
