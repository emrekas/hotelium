# booking/ReservationAssignedUnitTimeRangeModel
type: object | 2 ops

## Fields
- from (string(date-time), req) - The start date and time of the period for which the unit is assigned to the reservation
- to (string(date-time), req) - The end date and time of the period for which the unit is assigned to the reservation

Nested in: [ReservationAssignedUnitModel](ReservationAssignedUnitModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/ReservationAssignedUnitTimeRangeModel`
