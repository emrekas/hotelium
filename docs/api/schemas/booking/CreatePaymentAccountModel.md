# booking/CreatePaymentAccountModel
type: object | 3 ops

## Fields
- accountNumber (string, null) - The account number (e.g. masked credit card number or last 4 digits)
- accountHolder (string, null) - The account holder (e.g. card holder)
- expiryMonth (string, null) - The credit card's expiration month
- expiryYear (string, null) - The credit card's expiration year
- paymentMethod (string, null) - The payment method (e.g. visa)
- payerEmail (string, null) - The email address of the shopper / customer
- payerReference (string, null) - The reference used to uniquely identify the shopper (e.g. user ID or account ID). Used for recurring payments
- isVirtual (boolean) - Indicates if the payment account is a virtual credit card. If not specified it defaults to 'false'
- inactiveReason (string, null) - A reason why account is inactive when PayerReference was not provided - DEPRECATED: InactiveReason is deprecated. To add a payment account that is not yet active, use a RegisteredCard instead

Nested in: [CreateBookingModel](CreateBookingModel.md), [CreateGroupModel](CreateGroupModel.md)
Reaches 3 operation(s) through nesting; run `tools/spec uses booking/CreatePaymentAccountModel`
