# rateplan/RatePlanServiceItemModel
type: object | 1 op

## Fields
- service ([EmbeddedServiceModel](EmbeddedServiceModel.md), req)
- grossPrice ([MonetaryValueModel](MonetaryValueModel.md), req)
- pricingMode (string, req) enum: Included|Additional - Whether the service price is included in or added to the base rate. The property defaults to `Included`.

Nested in: [RatePlanItemModel](RatePlanItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/RatePlanServiceItemModel`
