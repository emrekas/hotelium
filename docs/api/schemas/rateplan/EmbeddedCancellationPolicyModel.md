# rateplan/EmbeddedCancellationPolicyModel
type: object | 2 ops

## Fields
- id (string, req) - The cancellation policy id
- code (string, null) - The code for the cancellation policy that can be shown in reports and table views
- name (string, null) - The name for the cancellation policy
- description (string, null) - The description for the cancellation policy
- periodPriorToArrival ([PeriodModel](PeriodModel.md))

Nested in: [RatePlanItemModel](RatePlanItemModel.md), [RatePlanModel](RatePlanModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses rateplan/EmbeddedCancellationPolicyModel`
