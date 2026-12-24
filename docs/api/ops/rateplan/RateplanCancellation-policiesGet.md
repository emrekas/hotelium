# GET /rateplan/v1/cancellation-policies
RateplanCancellation-policiesGet | service: rateplan | tag: CancellationPolicy | kind: read
Summary: Get all cancellation policies.
Get the list of cancellation policies.
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.cancellation_policies.read

## Parameters
- propertyId (query, string, opt) - Filter cancellation policies by the specified property
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Success. -> [CancellationPolicyListModel](../../schemas/rateplan/CancellationPolicyListModel.md)
- cancellationPolicies (array<[CancellationPolicyItemModel](../../schemas/rateplan/CancellationPolicyItemModel.md)>, req) - List of cancellation policies
  - id (string, req) - Id
  - name (string, req) [len 1..] - Name
  - code (string, req) - The code for the cancellation policy
  - description (string, req) [len 1..] - Description
  - propertyId (string, req) - The id of the property where the cancellation policy was created
  - periodFromReference ([PeriodModel](../../schemas/rateplan/PeriodModel.md), req)
  - reference (string, req) enum: PriorToArrival|AfterBooking - The due date for the cancellation policy will be calculated based on this reference point, and the defined time period. Examples: - 1 day and 12 hours prior to arrival - 0 prior to arrival (meaning, cancellations are always free) - 24 hours after booking - 0 after booking (meaning, cancellations ar never free)
  - fee ([FeeDetailsModel](../../schemas/rateplan/FeeDetailsModel.md), req)
- count (integer(int64), req) - Total count of items
204 No cancellation policies could be found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CancellationPolicyListModel](../../schemas/rateplan/CancellationPolicyListModel.md) ; feeds: [RateplanCancellation-policiesByIdDelete](RateplanCancellation-policiesByIdDelete.md), [RateplanCancellation-policiesByIdGet](RateplanCancellation-policiesByIdGet.md), [RateplanCancellation-policiesByIdPatch](RateplanCancellation-policiesByIdPatch.md), [RateplanRate-plansByIdPut](RateplanRate-plansByIdPut.md), [RateplanRate-plansPost](RateplanRate-plansPost.md)
