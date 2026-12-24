# finance/ActionModel[RoutingAction,NotAllowedRoutingActionReason]
type: object | 2 ops

## Fields
- action (string, req) enum: Delete|Modify
- isAllowed (boolean, req)
- reasons (array<[ActionReasonModel[NotAllowedRoutingActionReason]](ActionReasonModel_NotAllowedRoutingActionReason.md)>, null)

Nested in: [RoutingModel](RoutingModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/ActionModel[RoutingAction,NotAllowedRoutingActionReason]`
