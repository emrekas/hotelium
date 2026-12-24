# booking/ReservationAssignedUnitModel
type: object | 2 ops

## Fields
- unit ([EmbeddedUnitModel](EmbeddedUnitModel.md), req)
- timeRanges (array<[ReservationAssignedUnitTimeRangeModel](ReservationAssignedUnitTimeRangeModel.md)>, req) - The time ranges for which the unit is assigned to the reservation

Nested in: [ReservationItemModel](ReservationItemModel.md), [ReservationModel](ReservationModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/ReservationAssignedUnitModel`
