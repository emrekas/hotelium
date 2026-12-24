# booking/Date
type: object | 7 ops

## Fields
- serviceDate (string(date), req) - The date the service is delivered
- count (integer(int32), null) - The number of services to book for this date. It defaults to the service offer count when not specified.
- amount ([MonetaryValueModel](MonetaryValueModel.md))

Nested in: [BookReservationServiceModel](BookReservationServiceModel.md)
Reaches 7 operation(s) through nesting; run `tools/spec uses booking/Date`
