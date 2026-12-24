# booking/ActionReasonModel[NotAllowedAuthorizationActionReason]
type: object | 2 ops

## Fields
- code (string, req) enum: OnlySuccessfulAuthorizationCanBeCanceled|OnlySuccessfulAuthorizationCanBeRefreshed|NonActiveAuthorizationCanNotBeRefreshed|OnlyPendingPaymentLinkAuthorizationCanBeExpired
- message (string, req) [len 1..]

Nested in: [ActionModel[AuthorizationAction,NotAllowedAuthorizationActionReason]](ActionModel_AuthorizationAction_NotAllowedAuthorizationActionReason.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/ActionReasonModel[NotAllowedAuthorizationActionReason]`
