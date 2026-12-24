# rateplan/EmbeddedRatePlanModel
type: object | 2 ops

## Fields
- id (string, req) - The rate plan id
- code (string, null) - The code for the rate plan that can be shown in reports and table views
- name (string, null) - The name for the rate plan
- description (string, null) - The description for the rate plan
- isSubjectToCityTax (boolean, req) - Whether the rate plan is subject to city tax or not

Nested in: [PricingRuleModel](PricingRuleModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses rateplan/EmbeddedRatePlanModel`
