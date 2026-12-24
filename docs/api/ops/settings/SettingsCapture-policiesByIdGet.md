# GET /settings/v1/capture-policies/{id}
SettingsCapture-policiesByIdGet | service: settings | tag: CapturePolicies | kind: read
Summary: Get a specific capture policy.
Get a specific capture policy.
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.capture_policies.read

## Parameters
- id (path, string, req) - The ID of the capture policy.

## Responses
200 Success. -> [CapturePolicyModel](../../schemas/settings/CapturePolicyModel.md)
- id (string, req) - The ID of the capture policy
- code (string, null) - The code of the capture policy
- captureNoShowFee (boolean, req) - Specify whether the no-show fee should be captured automatically, when a reservation is set to no-show
- captureCancellationFee (boolean, req) - Specify whether the cancellation fee should be captured automatically, when a reservation is cancelled
- capturePrepayment (boolean, req) - Specify if prepayments should be captured automatically, when a reservation is created or its payment account changed
- postOtaBankTransferOnCheckOut (boolean, req) - Specify if reservations coming from source or channel Booking.com will be automatically marked as paid on check-out. Caution: only select this, if you configured Booking.com > Finance to be 'Payments by Booking.com'
- capturePayment (string, req) enum: Manual|CheckIn|CheckOut - Specify if and when payments should be captured automatically.
- propertyId (string, req) - The property this capture policy is valid for

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CapturePolicyModel](../../schemas/settings/CapturePolicyModel.md) ; needs: id <- [SettingsCapture-policiesGet](SettingsCapture-policiesGet.md)
