# rateplan/CompanyRatePlanModel
type: object | 2 ops

## Fields
- id (string, req) - Company ID that can use this rate plan
- code (string, req) - The code of the company that can book this rate plan
- corporateCode (string, req) - Company rate plan code, identifying the company + rate plan pair. Is used is offers.
- name (string, req) [len 1..] - The name of the company that can book this rate plan

Nested in: [RatePlanItemModel](RatePlanItemModel.md), [RatePlanModel](RatePlanModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses rateplan/CompanyRatePlanModel`
