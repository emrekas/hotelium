# booking/ActionModel[AuthorizationAction,NotAllowedAuthorizationActionReason]
type: object | 2 ops

## Fields
- action (string, req) enum: Cancel|Refresh|ExpirePaymentLink
- isAllowed (boolean, req)
- reasons (array<[ActionReasonModel[NotAllowedAuthorizationActionReason]](ActionReasonModel_NotAllowedAuthorizationActionReason.md)>, null)

Nested in: [AuthorizationModel](AuthorizationModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/ActionModel[AuthorizationAction,NotAllowedAuthorizationActionReason]`
