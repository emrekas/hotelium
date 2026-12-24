# logs/ReservationServiceChangeModel
type: object | 1 op

## Fields
- serviceId (string, req) [len 1..] - The id of the service booked
- count (integer(int32), null) - The number of services booked for each service date
- amount ([AmountModel](AmountModel.md))
- totalAmount ([AmountModel](AmountModel.md))
- serviceDate (string(date), req) - The service date

Nested in: [ReservationAddedChangeModel](ReservationAddedChangeModel.md), [ReservationChangeModel](ReservationChangeModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses logs/ReservationServiceChangeModel`
