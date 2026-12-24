# booking/ActionModel[BlockAction,NotAllowedBlockActionReason]
type: object | 2 ops

## Fields
- action (string, req) enum: Delete|Confirm|Release|Cancel|Pickup|Modify|Wash|SetToOptional
- isAllowed (boolean, req)
- reasons (array<[ActionReasonModel[NotAllowedBlockActionReason]](ActionReasonModel_NotAllowedBlockActionReason.md)>, null)

Nested in: [BlockItemModel](BlockItemModel.md), [BlockModel](BlockModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/ActionModel[BlockAction,NotAllowedBlockActionReason]`
