# GET /rateplan/v1/no-show-policies/{id}
RateplanNo-show-policiesByIdGet | service: rateplan | tag: NoShowPolicy | kind: read
Summary: Get a specific no-show policy.
Get a specific no-show policy.
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.no_show_policies.read

## Parameters
- id (path, string, req) - The id of the no-show policy.
- languages (query, array<string>, opt) - 'all' or comma separated list of two-letter language codes (ISO Alpha-2)

## Responses
200 Success. -> [NoShowPolicyModel](../../schemas/rateplan/NoShowPolicyModel.md)
- id (string, req) - The no-show policy id
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the policy
- name (map<string,string>, req) - The name for the no-show policy
- description (map<string,string>, req) - The description for the no-show policy
- propertyId (string, req) - The id of the property where the no-show policy was created
- fee ([FeeDetailsModel](../../schemas/rateplan/FeeDetailsModel.md), req)
  - vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - VAT that applies for the fee
  - fixedValue ([MonetaryValueModel](../../schemas/rateplan/MonetaryValueModel.md))
  - percentValue ([PercentValueModel](../../schemas/rateplan/PercentValueModel.md))

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [NoShowPolicyModel](../../schemas/rateplan/NoShowPolicyModel.md) ; needs: id <- [RateplanNo-show-policiesGet](RateplanNo-show-policiesGet.md), [RateplanNo-show-policiesPost](RateplanNo-show-policiesPost.md)
