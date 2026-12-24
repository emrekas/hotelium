# booking/ServiceDateItemModel
type: object | 5 ops

## Fields
- serviceDate (string(date), req) - The date this service is delivered
- count (integer(int32), req) - The count of booked services
- amount ([AmountModel](AmountModel.md), req)
- isMandatory (boolean, req) - Rate plans can have additional services. When booking an offer for such rate plans, those services are automatically booked. They are marked as mandatory and they cannot be removed.

Nested in: [ReservationServiceItemModel](ReservationServiceItemModel.md)
Reaches 5 operation(s) through nesting; run `tools/spec uses booking/ServiceDateItemModel`
