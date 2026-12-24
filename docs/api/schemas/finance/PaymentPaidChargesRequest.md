# finance/PaymentPaidChargesRequest
type: object | 5 ops

## Fields
- chargeId (string, req) - The ID of the charge being paid
- amount (number(double), req) - The amount being covered with the payment. If not provided it is assumed that the payment is covering the full amount of the charge

Nested in: [CreateAccountPaymentRequest](CreateAccountPaymentRequest.md), [CreateAuthorizationPaymentRequest](CreateAuthorizationPaymentRequest.md), [CreateCustomPaymentRequest](CreateCustomPaymentRequest.md), [CreatePaymentLinkRequest](CreatePaymentLinkRequest.md), [CreateTerminalPaymentRequest](CreateTerminalPaymentRequest.md)
Reaches 5 operation(s) through nesting; run `tools/spec uses finance/PaymentPaidChargesRequest`
