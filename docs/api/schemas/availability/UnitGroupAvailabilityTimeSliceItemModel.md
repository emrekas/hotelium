# availability/UnitGroupAvailabilityTimeSliceItemModel
type: object | 1 op

## Fields
- from (string(date-time), req) - Date and time the time slice begins
- to (string(date-time), req) - Date and time the time slice ends
- property ([PropertyAvailabilityModel](PropertyAvailabilityModel.md), req)
- unitGroups (array<[UnitGroupAvailabilityItemModel](UnitGroupAvailabilityItemModel.md)>, req) - List of unit group availabilities for this time slice

Nested in: [AvailableUnitGroupListModel](AvailableUnitGroupListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses availability/UnitGroupAvailabilityTimeSliceItemModel`
