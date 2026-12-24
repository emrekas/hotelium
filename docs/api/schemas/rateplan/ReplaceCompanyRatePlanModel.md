# rateplan/ReplaceCompanyRatePlanModel
type: object | 1 op

## Fields
- id (string, req) - Company ID that can use this rate plan
- corporateCode (string, null) - Optional rate plan code that is used by the company. Default is companyCode-ratePlanCode. Same code can be specified for several rate plans in one company. No two companies can have a rate plan with the same code.

Nested in: [ReplaceRatePlanModel](ReplaceRatePlanModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/ReplaceCompanyRatePlanModel`
