# rateplan/CorporateCodeModel
type: object | 1 op

## Fields
- code (string, req) - The corporate rate code
- companyId (string, req) - The company ID
- companyCode (string, req) - The company code
- companyName (string, req) [len 1..] - The company name
- ratePlanId (string, req) - The rate plan ID

Nested in: [CorporateCodeListModel](CorporateCodeListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/CorporateCodeModel`
