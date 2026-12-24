# settings/CityTaxPricingRuleModel
type: object | 2 ops

## Fields
- value (number(double), req) - Fixed value of the tax for the price of up to the MaxPrice
- maxPrice (number(double), req) - The maximum price this rule applies to (inclusive)

Nested in: [CityTaxModel](CityTaxModel.md), [CreateCityTaxModel](CreateCityTaxModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses settings/CityTaxPricingRuleModel`
