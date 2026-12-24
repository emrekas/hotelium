# booking/ReservationServiceListModel
type: object | 1 op

## Fields
- services (array<[ReservationServiceItemModel](ReservationServiceItemModel.md)>, req) - The list of services booked for the reservation
- count (integer(int64), req) - Total count of items

Used by (response): [BookingReservationsByIdServicesGet](../../ops/booking/BookingReservationsByIdServicesGet.md)
