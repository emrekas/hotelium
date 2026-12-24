# rateplan/SurchargeModel
type: object | 4 ops

## Fields
- adults (integer(int32), req) - The total numbers of adults
- type (string, req) enum: Absolute|Percent - Specifies how to interpret 'Value'
- value (number(double), req) - The percent or absolute value (in the rate plan's currency) of the surcharge

Nested in: [CreateRatePlanModel](CreateRatePlanModel.md), [RatePlanItemModel](RatePlanItemModel.md), [RatePlanModel](RatePlanModel.md), [ReplaceRatePlanModel](ReplaceRatePlanModel.md)
Reaches 4 operation(s) through nesting; run `tools/spec uses rateplan/SurchargeModel`
