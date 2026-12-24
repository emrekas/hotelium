# rateplan/CreateNoShowPolicyModel
type: object | 1 op

## Fields
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the no-show policy, used to assemble its id
- name (map<string,string>, req) - The name for the no-show policy
- description (map<string,string>, req) - The description for the no-show policy
- propertyId (string, req) - The id of the property where the no-show policy will be created
- fee ([FeeDetailsModel](FeeDetailsModel.md), req)

Example: {"code":"NONREF","description":{"de":"100% of the accommodation fees, for the complete stay.","en":"100% of the accommodation fees, for the complete stay."},"fee":{"fixedValue":{"amount":100,"currency":"EUR"},"vatType":"Null"},"name":{"de":"No-Show Fee","en":"No-Show Fee"},"propertyId":"MUC"}

Used by (request): [RateplanNo-show-policiesPost](../../ops/rateplan/RateplanNo-show-policiesPost.md)
