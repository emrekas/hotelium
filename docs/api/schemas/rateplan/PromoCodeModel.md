# rateplan/PromoCodeModel
type: object | 1 op

## Fields
- code (string, req) - The code of special rate or discount or agreement between the hotel and an organization
- relatedRateplanIds (array<string>, req) - All rate plan IDs having this code

Nested in: [PromoCodeListModel](PromoCodeListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/PromoCodeModel`
