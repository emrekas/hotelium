# booking/BookingCreatedModel
type: object | 2 ops

## Fields
- id (string, req) - Booking id
- reservationIds (array<[ReservationCreatedModel](ReservationCreatedModel.md)>, req) - List of ids for newly created reservations

Example: {"id":"XPGMSXGF","reservationIds":[{"id":"XPGMSXGF-1"},{"id":"XPGMSXGF-2"}]}

Used by (response): [BookingBookings$forcePost](../../ops/booking/BookingBookings_forcePost.md), [BookingBookingsPost](../../ops/booking/BookingBookingsPost.md)
