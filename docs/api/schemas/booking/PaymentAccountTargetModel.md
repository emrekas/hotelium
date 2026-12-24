# booking/PaymentAccountTargetModel
type: object | 6 ops

## Fields
- type (string, req) enum: Booking|Reservation - Payment account target type
- id (string, req) - Booking or reservation id

Nested in: [CreateAuthorizationPaymentAccountRequest](CreateAuthorizationPaymentAccountRequest.md), [CreatePaymentLinkPaymentAccountRequest](CreatePaymentLinkPaymentAccountRequest.md), [CreateStoredPaymentMethodAuthorizationPaymentAccountRequest](CreateStoredPaymentMethodAuthorizationPaymentAccountRequest.md), [CreateTerminalPaymentAccountRequest](CreateTerminalPaymentAccountRequest.md), [PaymentAccountV2Model](PaymentAccountV2Model.md)
Reaches 6 operation(s) through nesting; run `tools/spec uses booking/PaymentAccountTargetModel`
