# rateplan/NoShowPolicyModel
type: object | 1 op

## Fields
- id (string, req) - The no-show policy id
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the policy
- name (map<string,string>, req) - The name for the no-show policy
- description (map<string,string>, req) - The description for the no-show policy
- propertyId (string, req) - The id of the property where the no-show policy was created
- fee ([FeeDetailsModel](FeeDetailsModel.md), req)

Example: {"code":"NOSHOW","description":{"de":"100% of the accommodation fees, for the complete stay. Reduced VAT applies.","en":"100% of the accommodation fees, for the complete stay. Reduced VAT applies."},"fee":{"percentValue":{"includeServiceIds":["MUC-BRK"],"limit":1,"percent":100},"vatType":"Reduced"},"id":"MUC-NOSHOW","name":{"de":"No-Show Fee","en":"No-Show Fee"},"propertyId":"MUC"}

Used by (response): [RateplanNo-show-policiesByIdGet](../../ops/rateplan/RateplanNo-show-policiesByIdGet.md)
