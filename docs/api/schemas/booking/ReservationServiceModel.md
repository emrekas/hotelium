# booking/ReservationServiceModel
type: object | 2 ops

## Fields
- service ([EmbeddedServiceModel](EmbeddedServiceModel.md), req)
- serviceDate (string(date), req) - The date this service is delivered
- count (integer(int32), req) - The count of booked services
- amount ([AmountModel](AmountModel.md), req)
- bookedAsExtra (boolean, req) - Whether this service is already booked as extra

Nested in: [TimeSliceModel](TimeSliceModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/ReservationServiceModel`
