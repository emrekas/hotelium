# finance/ExternalReference
type: object | 6 ops

## Fields
- merchantReference (string, req) [len 1..] - The merchant reference ('order number')
- pspReference (string, req) [len 1..] - The globally unique identifier of this payment in the reports of the payment service

Nested in: [FolioPaymentModel](FolioPaymentModel.md), [PaymentModel](PaymentModel.md), [RefundModel](RefundModel.md)
Reaches 6 operation(s) through nesting; run `tools/spec uses finance/ExternalReference`
