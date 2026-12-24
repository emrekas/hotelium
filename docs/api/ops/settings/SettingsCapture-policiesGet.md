# GET /settings/v1/capture-policies
SettingsCapture-policiesGet | service: settings | tag: CapturePolicies | kind: read
Summary: Get all capture policies.
Get the list of capture policies.
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.capture_policies.read

## Parameters
- propertyId (query, string, opt) - Filter capture policies by the specified property
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Success. -> [CapturePolicyListModel](../../schemas/settings/CapturePolicyListModel.md)
- capturePolicies (array<[CapturePolicyItemModel](../../schemas/settings/CapturePolicyItemModel.md)>, req) - List of capture policies
  - id (string, req) - The ID of the capture policy
  - code (string, req) - The code of the capture policy
  - captureNoShowFee (boolean, req) - Specify whether the no-show fee should be captured automatically, when a reservation is set to no-show
  - captureCancellationFee (boolean, req) - Specify whether the cancellation fee should be captured automatically, when a reservation is cancelled
  - capturePrepayment (boolean, req) - Specify if prepayments should be captured automatically, when a reservation is created or its payment account changed
  - postOtaBankTransferOnCheckOut (boolean, req) - Specify if reservations coming from source or channel Booking.com will be automatically marked as paid on check-out. Caution: only select this, if you configured Booking.com > Finance to be 'Payments by Booking.com'
  - capturePayment (string, req) enum: Manual|CheckIn|CheckOut - Specify if and when payments should be captured automatically.
  - propertyId (string, req) - The property this capture policy is valid for
- count (integer(int64), req) - Total count of items
204 No capture policies could be found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CapturePolicyListModel](../../schemas/settings/CapturePolicyListModel.md) ; feeds: [SettingsCapture-policiesByIdGet](SettingsCapture-policiesByIdGet.md), [SettingsCapture-policiesByIdPatch](SettingsCapture-policiesByIdPatch.md)
