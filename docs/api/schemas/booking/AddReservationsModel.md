# booking/AddReservationsModel
type: object | 2 ops
With this request you can add reservations to an existing booking

## Fields
- reservations (array<[CreateReservationModel](CreateReservationModel.md)>, req) - List of reservations to add to the existing booking
- transactionReference (string, null) - The reference of a payment transaction. This should be set when a payment transaction has been initiated and should be used to complete the transaction upon reservation creation. When set, the payment transaction completion is always triggered regardless of the reservation guarantee type and payment automation settings.

Used by (request): [BookingBookingsByIdReservations$forcePost](../../ops/booking/BookingBookingsByIdReservations_forcePost.md), [BookingBookingsByIdReservationsPost](../../ops/booking/BookingBookingsByIdReservationsPost.md)
