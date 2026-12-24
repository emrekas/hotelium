# booking/BookingItemModel
type: object | 1 op
A booking holds all shared metadata for a set of reservations

## Fields
- id (string, req) - Booking id
- groupId (string, null) - Group id
- booker ([BookerModel](BookerModel.md))
- paymentAccount ([PaymentAccountModel](PaymentAccountModel.md))
- hasActivePaymentAccount (boolean) - True if the booking has at least one active payment account, false otherwise. This is a read-only property and is not set by the client. It is used to determine if the booking has an active payment account without having to retrieve the payment account details.
- registeredCard ([RegisteredCardModel](RegisteredCardModel.md))
- comment (string, null) - Additional information and comments
- bookerComment (string, null) - Additional information and comment by the booker
- created (string(date-time), req) - Date of creation
- modified (string(date-time), req) - Date of last modification
- reservations (array<[BookingReservationModel](BookingReservationModel.md)>, null) - Reservations within this booking

Nested in: [BookingListModel](BookingListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses booking/BookingItemModel`
