# availability/ServiceAvailabilityTimeSliceItemModel
type: object | 1 op

## Fields
- from (string(date-time), req) - Date and time the time slice begins
- to (string(date-time), req) - Date and time the time slice ends
- services (array<[ServiceAvailabilityItemModel](ServiceAvailabilityItemModel.md)>, req) - List of services availabilities for this time slice

Nested in: [AvailableServiceListModel](AvailableServiceListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses availability/ServiceAvailabilityTimeSliceItemModel`
