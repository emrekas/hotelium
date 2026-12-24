# booking/RegisteredCardModel
type: object | 9 ops
Use registered card when you need to show details about a card you intend to add to the booking/reservation in the future as a real payment account. It is NOT a replacement of the deprecated PaymentAccount field.

## Fields
- cardNumber (string, null) [len ..4] - The last 4 characters of the card number
- cardHolder (string, null) - The account holder (e.g. cardholder)
- expiryMonth (string, null) - The credit card's expiration month
- expiryYear (string, null) - The credit card's expiration year
- paymentMethod (string, null) - The payment method (e.g. Visa)
- payerEmail (string, null) - The email address of the shopper / customer
- note (string, null) - Optional information, e.g. about card activation or failure to do so
- isVirtual (boolean) - Indicates if the payment account is a virtual credit card.

Nested in: [BookingItemModel](BookingItemModel.md), [BookingModel](BookingModel.md), [BookingReservationModel](BookingReservationModel.md), [CreateBookingModel](CreateBookingModel.md), [CreateGroupModel](CreateGroupModel.md), [CreateReservationModel](CreateReservationModel.md), [ReservationItemModel](ReservationItemModel.md), [ReservationModel](ReservationModel.md)
Reaches 9 operation(s) through nesting; run `tools/spec uses booking/RegisteredCardModel`
