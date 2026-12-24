# settings/ActionModel[TimeSliceDefinitionAction,NotAllowedTimeSliceDefinitionActionReason]
type: object | 2 ops

## Fields
- action (string, req) enum: ModifyCheckInCheckOutTime|Delete
- isAllowed (boolean, req)
- reasons (array<[ActionReasonModel[NotAllowedTimeSliceDefinitionActionReason]](ActionReasonModel_NotAllowedTimeSliceDefinitionActionReason.md)>, null)

Nested in: [TimeSliceDefinitionModel](TimeSliceDefinitionModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses settings/ActionModel[TimeSliceDefinitionAction,NotAllowedTimeSliceDefinitionActionReason]`
