# booking/ActionModel[GroupAction,NotAllowedGroupActionReason]
type: object | 2 ops

## Fields
- action (string, req) enum: Delete
- isAllowed (boolean, req)
- reasons (array<[ActionReasonModel[NotAllowedGroupActionReason]](ActionReasonModel_NotAllowedGroupActionReason.md)>, null)

Nested in: [GroupItemModel](GroupItemModel.md), [GroupModel](GroupModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/ActionModel[GroupAction,NotAllowedGroupActionReason]`
