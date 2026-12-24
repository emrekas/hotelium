# booking/ReservationsCreatedModel
type: object | 3 ops

## Fields
- reservationIds (array<[ReservationCreatedModel](ReservationCreatedModel.md)>, req) - List of ids for newly created reservations

Example: {"reservationIds":[{"id":"XPGMSXGF-1"},{"id":"XPGMSXGF-2"}]}

Used by (response): [BookingBookingsByIdReservations$forcePost](../../ops/booking/BookingBookingsByIdReservations_forcePost.md), [BookingBookingsByIdReservationsPost](../../ops/booking/BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](../../ops/booking/BookingGroupsByIdReservationsPost.md)
