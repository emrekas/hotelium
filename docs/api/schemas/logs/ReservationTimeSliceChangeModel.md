# logs/ReservationTimeSliceChangeModel
type: object | 1 op

## Fields
- ratePlanId (string, null) - The rate plan id for this time slice
- from (string(date-time), req) - The start date and time for this time slice
- to (string(date-time), req) - The end date and time for this time slice
- unitId (string, null) - The assigned unit id for this time slice
- amount ([AmountModel](AmountModel.md))

Nested in: [ReservationAddedChangeModel](ReservationAddedChangeModel.md), [ReservationChangeModel](ReservationChangeModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses logs/ReservationTimeSliceChangeModel`
