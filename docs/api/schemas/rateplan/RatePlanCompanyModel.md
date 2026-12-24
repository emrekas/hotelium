# rateplan/RatePlanCompanyModel
type: object | 2 ops

## Fields
- id (string, req) - Rate plan ID that is used by this company
- code (string, req) - Rate plan code that is used by this company
- corporateCode (string, null) - Company rate plan code, identifying the company + rate plan pair. Is used is offers.
- name (string, req) [len 1..] - The name of the rate plan

Nested in: [CompanyModel](CompanyModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses rateplan/RatePlanCompanyModel`
