# logs/ReservationPaymentAccountChangeModel
type: object | 1 op

## Fields
- accountNumber (string, null) - The account number (e.g. masked credit card number or last 4 digits)
- accountHolder (string, null) - The account holder (e.g. card holder)
- expiryMonth (string, null) - The credit card's expiration month
- expiryYear (string, null) - The credit card's expiration year
- paymentMethod (string, null) - The payment method (e.g. visa)
- payerEmail (string, null) - The email address of the shopper / customer
- isVirtual (boolean, null) - Indicates if the payment account is a virtual credit card
- isActive (boolean, null) - Indicates if the payment account can be used for capturing payments. A payment account is active, when it has a valid payer reference set

Nested in: [ReservationAddedChangeModel](ReservationAddedChangeModel.md), [ReservationChangedChangeModel](ReservationChangedChangeModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses logs/ReservationPaymentAccountChangeModel`
