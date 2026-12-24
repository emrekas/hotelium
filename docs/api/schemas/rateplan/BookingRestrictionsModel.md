# rateplan/BookingRestrictionsModel
type: object | 4 ops

## Fields
- minAdvance ([PeriodModel](PeriodModel.md))
- maxAdvance ([PeriodModel](PeriodModel.md))
- lateBookingUntil (string, null) - Time of day until the late booking can be made for this rate plan Restrictions: - the time has to be between the check-in (excl.) and check-out time (excl.) - can only be set, if MinAdvance is not set

Nested in: [CreateRatePlanModel](CreateRatePlanModel.md), [RatePlanItemModel](RatePlanItemModel.md), [RatePlanModel](RatePlanModel.md), [ReplaceRatePlanModel](ReplaceRatePlanModel.md)
Reaches 4 operation(s) through nesting; run `tools/spec uses rateplan/BookingRestrictionsModel`
