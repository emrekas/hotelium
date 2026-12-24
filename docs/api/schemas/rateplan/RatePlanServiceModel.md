# rateplan/RatePlanServiceModel
type: object | 3 ops

## Fields
- serviceId (string, req) - Service id to be included in the rate plan
- grossPrice ([MonetaryValueModel](MonetaryValueModel.md), req)
- pricingMode (string, null) enum: Included|Additional - Whether the service price is included in or added to the base rate. The property defaults to `Included`.

Nested in: [CreateRatePlanModel](CreateRatePlanModel.md), [RatePlanModel](RatePlanModel.md), [ReplaceRatePlanModel](ReplaceRatePlanModel.md)
Reaches 3 operation(s) through nesting; run `tools/spec uses rateplan/RatePlanServiceModel`
