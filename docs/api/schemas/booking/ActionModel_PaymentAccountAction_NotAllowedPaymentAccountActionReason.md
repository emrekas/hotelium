# booking/ActionModel[PaymentAccountAction,NotAllowedPaymentAccountActionReason]
type: object | 2 ops

## Fields
- action (string, req) enum: Cancel|ExpirePaymentLink
- isAllowed (boolean, req)
- reasons (array<[ActionReasonModel[NotAllowedPaymentAccountActionReason]](ActionReasonModel_NotAllowedPaymentAccountActionReason.md)>, null)

Nested in: [PaymentAccountV2Model](PaymentAccountV2Model.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/ActionModel[PaymentAccountAction,NotAllowedPaymentAccountActionReason]`
