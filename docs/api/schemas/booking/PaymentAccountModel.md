# booking/PaymentAccountModel
type: object | 6 ops
DEPRECATED: PaymentAccountModel is deprecated, use `/booking/v1/payment-accounts` instead. This model will be removed on May 15, 2026.

## Fields
- accountNumber (string, null) - The account number (e.g. masked credit card number or last 4 digits)
- accountHolder (string, null) - The account holder (e.g. card holder)
- expiryMonth (string, null) - The credit card's expiration month
- expiryYear (string, null) - The credit card's expiration year
- paymentMethod (string, null) - The payment method (e.g. Visa)
- payerEmail (string, null) - The email address of the shopper / customer
- payerReference (string, null) - The payer reference. It is used to make recurring captures and its usage is allowed only in the scope of the booking. For the reason above this is a write-only field.
- isVirtual (boolean) - Indicates if the payment account is a virtual credit card. If not specified it defaults to 'false'
- isActive (boolean, req) - Indicates if the payment account can be used for capturing payments. A payment account is active, when it has a valid payer reference set
- inactiveReason (string, null) - A reason why account is inactive

Nested in: [BookingItemModel](BookingItemModel.md), [BookingModel](BookingModel.md), [BookingReservationModel](BookingReservationModel.md), [GroupItemModel](GroupItemModel.md), [GroupModel](GroupModel.md), [ReservationItemModel](ReservationItemModel.md), [ReservationModel](ReservationModel.md)
Reaches 6 operation(s) through nesting; run `tools/spec uses booking/PaymentAccountModel`
