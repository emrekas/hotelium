# settings/CreateTimeSliceDefinitionModel
type: object | 1 op

## Fields
- name (string, req) [len 1..] - The name of the time slice definition
- template (string, req) enum: DayUse|OverNight - The choice between over-night, which will be from check-in to check-out time, or day-use, which is from check-out to check-in time
- checkInTime (string, req) - The check-in time for the time slice definition
- checkOutTime (string, req) - The check-out time for the time slice definition

Example: {"checkInTime":"17:00:00","checkOutTime":"11:00:00","name":"Over Night","template":"OverNight"}

Used by (request): [SettingsPropertiesByPropertyIdTime-slice-definitionsPost](../../ops/settings/SettingsPropertiesByPropertyIdTime-slice-definitionsPost.md)
