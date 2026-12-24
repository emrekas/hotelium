# finance/ActionModel[PaymentAction,NotAllowedPaymentActionReason]
type: object | 2 ops

## Fields
- action (string, req) enum: Cancel|OnlineRefund|ManualRefund|FullOnlineRefund|ClassifyAsDeposit
- isAllowed (boolean, req)
- reasons (array<[ActionReasonModel[NotAllowedPaymentActionReason]](ActionReasonModel_NotAllowedPaymentActionReason.md)>, null)

Nested in: [FolioPaymentModel](FolioPaymentModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/ActionModel[PaymentAction,NotAllowedPaymentActionReason]`
