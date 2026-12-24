# finance/ActionReasonModel[NotAllowedPaymentActionReason]
type: object | 2 ops

## Fields
- code (string, req) enum: CancelNotAllowedForPaymentNotInStatusPending|CancelNotAllowedForPaymentNotOfPaymentLinkType|OnlineRefundNotAllowedForRestrictedPaymentMethodOrAcquirer|ManualRefundNotAllowedWhenOnlineRefundIsPossible|CancelNotAllowedForIncompletePaymentLink|ClassifyAsDepositNotAllowedForIneligiblePayment|ClassifyAsDepositNotAllowedForPaymentNotInStatusSuccess|ClassifyAsDepositNotAllowedForPaymentAlreadyClassified
- message (string, req) [len 1..]

Nested in: [ActionModel[PaymentAction,NotAllowedPaymentActionReason]](ActionModel_PaymentAction_NotAllowedPaymentActionReason.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/ActionReasonModel[NotAllowedPaymentActionReason]`
