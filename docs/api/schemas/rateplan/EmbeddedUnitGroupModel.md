# rateplan/EmbeddedUnitGroupModel
type: object | 2 ops

## Fields
- id (string, req) - The unit group id
- code (string, null) - The code for the unit group that can be shown in reports and table views
- name (string, null) - The name for the unit group
- description (string, null) - The description for the unit group
- type (string, null) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - The unit group type

Nested in: [RatePlanItemModel](RatePlanItemModel.md), [RatePlanModel](RatePlanModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses rateplan/EmbeddedUnitGroupModel`
