# GET /rateplan/v1/cancellation-policies/{id}
RateplanCancellation-policiesByIdGet | service: rateplan | tag: CancellationPolicy | kind: read
Summary: Get a specific cancellation policy.
Get a specific cancellation policy.
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.cancellation_policies.read

## Parameters
- id (path, string, req) - The id of the cancellation policy.
- languages (query, array<string>, opt) - 'all' or comma separated list of two-letter language codes (ISO Alpha-2)

## Responses
200 Success. -> [CancellationPolicyModel](../../schemas/rateplan/CancellationPolicyModel.md)
- id (string, req) - The cancellation policy id
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the policy
- name (map<string,string>, req) - The name for the cancellation policy
- description (map<string,string>, req) - The description for the cancellation policy
- propertyId (string, req) - The id of the property where the cancellation policy was created
- periodFromReference ([PeriodModel](../../schemas/rateplan/PeriodModel.md), req)
  - hours (integer(int64), null) - The number of hours within the period
  - days (integer(int32), null) - The number of days within the period
  - months (integer(int32), null) - The number of months within the period
- reference (string, req) enum: PriorToArrival|AfterBooking - The due date for the cancellation policy will be calculated based on this reference point, and the defined time period. Examples: - 1 day and 12 hours prior to arrival - 0 prior to arrival (meaning, cancellations are always free) - 24 hours after booking - 0 after booking (meaning, cancellations ar never free)
- fee ([FeeDetailsModel](../../schemas/rateplan/FeeDetailsModel.md), req)
  - vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - VAT that applies for the fee
  - fixedValue ([MonetaryValueModel](../../schemas/rateplan/MonetaryValueModel.md))
  - percentValue ([PercentValueModel](../../schemas/rateplan/PercentValueModel.md))

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CancellationPolicyModel](../../schemas/rateplan/CancellationPolicyModel.md) ; needs: id <- [RateplanCancellation-policiesGet](RateplanCancellation-policiesGet.md), [RateplanCancellation-policiesPost](RateplanCancellation-policiesPost.md)
