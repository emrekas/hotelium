# rateplan/CorporateCodeListModel
type: object | 1 op

## Fields
- corporateCodes (array<[CorporateCodeModel](CorporateCodeModel.md)>, req) - List of existing corporate codes
- count (integer(int64), req) - Total count of items

Example: {"corporateCodes":[{"code":"APALEO-NONREF","companyCode":"UMBRELLA","companyId":"MUC-UMBRELLA","companyName":"Umbrella Corp.","ratePlanId":"RP-APALEO-NONREF"}],"count":1}

Used by (response): [RateplanCorporate-codesCodesGet](../../ops/rateplan/RateplanCorporate-codesCodesGet.md)
