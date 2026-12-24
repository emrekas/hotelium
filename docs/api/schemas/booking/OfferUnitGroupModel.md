# booking/OfferUnitGroupModel
type: object | 3 ops

## Fields
- id (string, req) - The unit group id
- code (string, req) - The code for the unit group that can be shown in reports and table views
- name (string, req) [len 1..] - The name for the unit group
- description (string, req) [len 1..] - The description for the unit group
- maxPersons (integer(int32), req) - Maximum number of persons for the unit group
- rank (integer(int32), null) - The unit group rank
- type (string, req) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - The unit group type

Nested in: [OfferModel](OfferModel.md), [ReservationStayOfferTimeSliceModel](ReservationStayOfferTimeSliceModel.md)
Reaches 3 operation(s) through nesting; run `tools/spec uses booking/OfferUnitGroupModel`
