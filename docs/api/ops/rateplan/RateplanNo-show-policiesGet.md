# GET /rateplan/v1/no-show-policies
RateplanNo-show-policiesGet | service: rateplan | tag: NoShowPolicy | kind: read
Summary: Get all no-show policies.
Get the list of no-show policies.
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.no_show_policies.read

## Parameters
- propertyId (query, string, opt) - Filter no-show policies by the specified property
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Success. -> [NoShowPolicyListModel](../../schemas/rateplan/NoShowPolicyListModel.md)
- noShowPolicies (array<[NoShowPolicyItemModel](../../schemas/rateplan/NoShowPolicyItemModel.md)>, req) - List of no-show policies
  - id (string, req) - The no-show policy id
  - code (string, req) - The code for the policy
  - name (string, req) [len 1..] - The name for the no-show policy
  - description (string, req) [len 1..] - The description for the no-show policy
  - propertyId (string, req) - The id of the property where the no-show policy was created
  - fee ([FeeDetailsModel](../../schemas/rateplan/FeeDetailsModel.md), req)
- count (integer(int64), req) - Total count of items
204 No no-show policies could be found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [NoShowPolicyListModel](../../schemas/rateplan/NoShowPolicyListModel.md) ; feeds: [RateplanNo-show-policiesByIdDelete](RateplanNo-show-policiesByIdDelete.md), [RateplanNo-show-policiesByIdGet](RateplanNo-show-policiesByIdGet.md), [RateplanNo-show-policiesByIdPatch](RateplanNo-show-policiesByIdPatch.md)
