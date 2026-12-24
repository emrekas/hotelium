# rateplan/CreatePricingRuleModel
type: object | 2 ops

## Fields
- baseRatePlanId (string, req) - The id of the rate plan that will be used as base when calculating the rates. The derivation level of the rate plan used as base rate plan cannot be greater than 2
- type (string, req) enum: Absolute|Percent - The type used to control the calculation of the difference to the rates of the defined base rate plan
- value (number(double), req) - The value used to control the calculation of the difference to the rates of the defined base rate plan. It can be a positive and a negative value. The system will prevent you to define a value that would lead to negative rates

Nested in: [CreateRatePlanModel](CreateRatePlanModel.md), [ReplaceRatePlanModel](ReplaceRatePlanModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses rateplan/CreatePricingRuleModel`
