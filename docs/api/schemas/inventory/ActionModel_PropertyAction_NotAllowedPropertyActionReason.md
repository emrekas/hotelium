# inventory/ActionModel[PropertyAction,NotAllowedPropertyActionReason]
type: object | 2 ops

## Fields
- action (string, req) enum: Delete|Archive|SetLive|Reset
- isAllowed (boolean, req)
- reasons (array<[ActionReasonModel[NotAllowedPropertyActionReason]](ActionReasonModel_NotAllowedPropertyActionReason.md)>, null)

Nested in: [PropertyItemModel](PropertyItemModel.md), [PropertyModel](PropertyModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses inventory/ActionModel[PropertyAction,NotAllowedPropertyActionReason]`
