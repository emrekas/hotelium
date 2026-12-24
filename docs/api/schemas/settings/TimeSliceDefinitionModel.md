# settings/TimeSliceDefinitionModel
type: object | 2 ops

## Fields
- id (string, req)
- name (string, req) [len 1..]
- template (string, req) enum: DayUse|OverNight
- checkInTime (string, req)
- checkOutTime (string, req)
- isUsed (boolean, req)
- actions (array<[ActionModel[TimeSliceDefinitionAction,NotAllowedTimeSliceDefinitionActionReason]](ActionModel_TimeSliceDefinitionAction_NotAllowedTimeSliceDefinitionActionReason.md)>, null)

Example: {"checkInTime":"17:00:00","checkOutTime":"11:00:00","id":"MUC-NIGHT","isUsed":true,"name":"Over Night","template":"OverNight"}

Used by (response): [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdGet](../../ops/settings/SettingsPropertiesByPropertyIdTime-slice-definitionsByIdGet.md)
Nested in: [TimeSliceDefinitionListModel](TimeSliceDefinitionListModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses settings/TimeSliceDefinitionModel`
