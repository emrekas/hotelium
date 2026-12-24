# rateplan/PricingRuleModel
type: object | 2 ops

## Fields
- baseRatePlan ([EmbeddedRatePlanModel](EmbeddedRatePlanModel.md), req)
- type (string, req) enum: Absolute|Percent - The type used to control the calculation of the difference to the rates of the defined base rate plan
- value (number(double), req) - The value used to control the calculation of the difference to the rates of the defined base rate plan. It can be a positive and a negative value

Nested in: [RatePlanItemModel](RatePlanItemModel.md), [RatePlanModel](RatePlanModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses rateplan/PricingRuleModel`
