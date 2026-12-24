# POST /rateplan/v1/cancellation-policies
RateplanCancellation-policiesPost | service: rateplan | tag: CancellationPolicy | kind: write
Summary: Create a cancellation policy.
Create a cancellation policy.
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.cancellation_policies.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateCancellationPolicyModel](../../schemas/rateplan/CreateCancellationPolicyModel.md)
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the cancellation policy, used to assemble its id
- name (map<string,string>, req) - The name for the cancellation policy
- description (map<string,string>, req) - The description for the cancellation policy
- propertyId (string, req) - The id of the property where the cancellation policy will be created
- periodFromReference ([PeriodModel](../../schemas/rateplan/PeriodModel.md))
  - hours (integer(int64), null) - The number of hours within the period
  - days (integer(int32), null) - The number of days within the period
  - months (integer(int32), null) - The number of months within the period
- reference (string, req) enum: PriorToArrival|AfterBooking - The due date for the cancellation policy will be calculated based on this reference point
- fee ([FeeDetailsModel](../../schemas/rateplan/FeeDetailsModel.md), req)
  - vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - VAT that applies for the fee
  - fixedValue ([MonetaryValueModel](../../schemas/rateplan/MonetaryValueModel.md))
  - percentValue ([PercentValueModel](../../schemas/rateplan/PercentValueModel.md))

## Responses
201 Cancellation policy successfully created. -> [CancellationPolicyCreatedModel](../../schemas/rateplan/CancellationPolicyCreatedModel.md) [headers: Location]
- id (string, req) - The cancellation policy ID

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CancellationPolicyCreatedModel](../../schemas/rateplan/CancellationPolicyCreatedModel.md), [CreateCancellationPolicyModel](../../schemas/rateplan/CreateCancellationPolicyModel.md) ; needs: body.propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md) ; feeds: [RateplanCancellation-policiesByIdDelete](RateplanCancellation-policiesByIdDelete.md), [RateplanCancellation-policiesByIdGet](RateplanCancellation-policiesByIdGet.md), [RateplanCancellation-policiesByIdPatch](RateplanCancellation-policiesByIdPatch.md), [RateplanRate-plansByIdPut](RateplanRate-plansByIdPut.md), [RateplanRate-plansPost](RateplanRate-plansPost.md)
