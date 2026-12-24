# booking/PaymentAccountV2Model
type: object | 2 ops

## Fields
- id (string, req) - Payment account id
- target ([PaymentAccountTargetModel](PaymentAccountTargetModel.md), req)
- created (string(date-time), req) - Date of creation
- updated (string(date-time), req) - Date of last modification
- externalReference ([ExternalPaymentAccountReferenceModel](ExternalPaymentAccountReferenceModel.md))
- status (string, req) enum: Pending|Success|Failure|Canceled|Expired - Status of the payment account
- failureReason (string, null) - Human-readable failure reason
- payerInteraction (string, req) enum: PciToken|Terminal|Authorization|PaymentLink - Payer interaction of the payment account
- paymentLink ([PaymentAccountPaymentLinkModel](PaymentAccountPaymentLinkModel.md))
- accountDetails ([PaymentAccountDetailsModel](PaymentAccountDetailsModel.md))
- isVirtual (boolean) - Indicates if the payment account is a virtual credit card. If not specified it defaults to 'false'
- actions (array<[ActionModel[PaymentAccountAction,NotAllowedPaymentAccountActionReason]](ActionModel_PaymentAccountAction_NotAllowedPaymentAccountActionReason.md)>, null) - The list of actions for payment account

Used by (response): [BookingPayment-accountsByIdGet](../../ops/booking/BookingPayment-accountsByIdGet.md)
Nested in: [PaymentAccountV2ListModel](PaymentAccountV2ListModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/PaymentAccountV2Model`
