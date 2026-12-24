# POST /rateplan/v1/no-show-policies
RateplanNo-show-policiesPost | service: rateplan | tag: NoShowPolicy | kind: write
Summary: Create a no-show policy.
Create a no-show policy.
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.no_show_policies.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateNoShowPolicyModel](../../schemas/rateplan/CreateNoShowPolicyModel.md)
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the no-show policy, used to assemble its id
- name (map<string,string>, req) - The name for the no-show policy
- description (map<string,string>, req) - The description for the no-show policy
- propertyId (string, req) - The id of the property where the no-show policy will be created
- fee ([FeeDetailsModel](../../schemas/rateplan/FeeDetailsModel.md), req)
  - vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - VAT that applies for the fee
  - fixedValue ([MonetaryValueModel](../../schemas/rateplan/MonetaryValueModel.md))
  - percentValue ([PercentValueModel](../../schemas/rateplan/PercentValueModel.md))

## Responses
201 No-show policy successfully created. -> [NoShowPolicyCreatedModel](../../schemas/rateplan/NoShowPolicyCreatedModel.md) [headers: Location]
- id (string, req) - The no-show policy ID

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateNoShowPolicyModel](../../schemas/rateplan/CreateNoShowPolicyModel.md), [NoShowPolicyCreatedModel](../../schemas/rateplan/NoShowPolicyCreatedModel.md) ; needs: body.propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md) ; feeds: [RateplanNo-show-policiesByIdDelete](RateplanNo-show-policiesByIdDelete.md), [RateplanNo-show-policiesByIdGet](RateplanNo-show-policiesByIdGet.md), [RateplanNo-show-policiesByIdPatch](RateplanNo-show-policiesByIdPatch.md)
