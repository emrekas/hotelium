# booking/EmbeddedUnitGroupModel
type: object | 9 ops

## Fields
- id (string, req) - The unit group id
- code (string, null) - The code for the unit group that can be shown in reports and table views
- name (string, null) - The name for the unit group
- description (string, null) - The description for the unit group
- type (string, null) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - The unit group type

Nested in: [BlockItemModel](BlockItemModel.md), [BlockModel](BlockModel.md), [BookingReservationModel](BookingReservationModel.md), [GroupBlockModel](GroupBlockModel.md), [ReservationItemModel](ReservationItemModel.md), [ReservationModel](ReservationModel.md), [TimeSliceModel](TimeSliceModel.md), [TimeSliceOfferItemModel](TimeSliceOfferItemModel.md)
Reaches 9 operation(s) through nesting; run `tools/spec uses booking/EmbeddedUnitGroupModel`
