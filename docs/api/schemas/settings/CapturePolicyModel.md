# settings/CapturePolicyModel
type: object | 1 op

## Fields
- id (string, req) - The ID of the capture policy
- code (string, null) - The code of the capture policy
- captureNoShowFee (boolean, req) - Specify whether the no-show fee should be captured automatically, when a reservation is set to no-show
- captureCancellationFee (boolean, req) - Specify whether the cancellation fee should be captured automatically, when a reservation is cancelled
- capturePrepayment (boolean, req) - Specify if prepayments should be captured automatically, when a reservation is created or its payment account changed
- postOtaBankTransferOnCheckOut (boolean, req) - Specify if reservations coming from source or channel Booking.com will be automatically marked as paid on check-out. Caution: only select this, if you configured Booking.com > Finance to be 'Payments by Booking.com'
- capturePayment (string, req) enum: Manual|CheckIn|CheckOut - Specify if and when payments should be captured automatically.
- propertyId (string, req) - The property this capture policy is valid for

Example: {"captureCancellationFee":false,"captureNoShowFee":false,"capturePayment":"CheckOut","capturePrepayment":true,"code":"CAP","id":"MUC-CAP","postOtaBankTransferOnCheckOut":false,"propertyId":"MUC"}

Used by (response): [SettingsCapture-policiesByIdGet](../../ops/settings/SettingsCapture-policiesByIdGet.md)
