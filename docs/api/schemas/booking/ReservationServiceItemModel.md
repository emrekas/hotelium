# booking/ReservationServiceItemModel
type: object | 5 ops

## Fields
- service ([ServiceModel](ServiceModel.md), req)
- totalAmount ([AmountModel](AmountModel.md), req)
- dates (array<[ServiceDateItemModel](ServiceDateItemModel.md)>, req) - The dates the service will be delivered with its price

Nested in: [BookingReservationModel](BookingReservationModel.md), [ReservationItemModel](ReservationItemModel.md), [ReservationModel](ReservationModel.md), [ReservationServiceListModel](ReservationServiceListModel.md)
Reaches 5 operation(s) through nesting; run `tools/spec uses booking/ReservationServiceItemModel`
