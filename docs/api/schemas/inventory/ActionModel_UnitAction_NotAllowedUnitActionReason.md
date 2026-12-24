# inventory/ActionModel[UnitAction,NotAllowedUnitActionReason]
type: object | 2 ops

## Fields
- action (string, req) enum: Delete|Archive
- isAllowed (boolean, req)
- reasons (array<[ActionReasonModel[NotAllowedUnitActionReason]](ActionReasonModel_NotAllowedUnitActionReason.md)>, null)

Nested in: [UnitItemModel](UnitItemModel.md), [UnitModel](UnitModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses inventory/ActionModel[UnitAction,NotAllowedUnitActionReason]`
