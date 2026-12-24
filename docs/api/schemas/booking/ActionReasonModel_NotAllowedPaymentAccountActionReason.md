# booking/ActionReasonModel[NotAllowedPaymentAccountActionReason]
type: object | 2 ops

## Fields
- code (string, req) enum: OnlySuccessfulPaymentAccountCanBeCanceled|OnlyPendingPaymentLinkPaymentAccountCanBeExpired
- message (string, req) [len 1..]

Nested in: [ActionModel[PaymentAccountAction,NotAllowedPaymentAccountActionReason]](ActionModel_PaymentAccountAction_NotAllowedPaymentAccountActionReason.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/ActionReasonModel[NotAllowedPaymentAccountActionReason]`
