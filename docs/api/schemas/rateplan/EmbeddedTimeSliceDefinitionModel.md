# rateplan/EmbeddedTimeSliceDefinitionModel
type: object | 2 ops

## Fields
- id (string, req) - The time slice definition id
- name (string, req) [len 1..] - The name for the time slice definition
- template (string, req) enum: DayUse|OverNight - The template used by the time slice defintion
- checkInTime (string, req) - The check-in time for reservations based on this rate plan
- checkOutTime (string, req) - The check-out time for reservations based on this rate plan

Nested in: [RatePlanItemModel](RatePlanItemModel.md), [RatePlanModel](RatePlanModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses rateplan/EmbeddedTimeSliceDefinitionModel`
