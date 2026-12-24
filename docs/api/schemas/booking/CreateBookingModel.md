# booking/CreateBookingModel
type: object | 2 ops
With this request you can create a booking

## Fields
- paymentAccount ([CreatePaymentAccountModel](CreatePaymentAccountModel.md))
- registeredCard ([RegisteredCardModel](RegisteredCardModel.md))
- booker ([BookerModel](BookerModel.md), req)
- comment (string, null) - Additional information and comments
- bookerComment (string, null) - Additional information and comments by the booker
- reservations (array<[CreateReservationModel](CreateReservationModel.md)>, req) - List of reservations to create
- transactionReference (string, null) - The reference of a payment transaction. This should be set when a payment transaction has been initiated and should be used to complete the transaction upon reservation creation. When set, the payment transaction completion is always triggered regardless of the reservation guarantee type and payment automation settings.

Used by (request): [BookingBookings$forcePost](../../ops/booking/BookingBookings_forcePost.md), [BookingBookingsPost](../../ops/booking/BookingBookingsPost.md)
