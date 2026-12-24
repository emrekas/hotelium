# booking/PaymentAccountDetailsModel
type: object | 3 ops

## Fields
- accountNumber (string, null) [len ..4] - The last 4 characters of the card or account number
- accountHolder (string, null) - The account or card holder
- expiryMonth (string, null) - The credit card's expiration month
- expiryYear (string, null) - The credit card's expiration year
- paymentMethod (string, null) - The payment method (e.g. visa)
- payerEmail (string(email), null) - The email address of the shopper / customer

Nested in: [CreateStoredPaymentMethodAuthorizationPaymentAccountRequest](CreateStoredPaymentMethodAuthorizationPaymentAccountRequest.md), [PaymentAccountV2Model](PaymentAccountV2Model.md)
Reaches 3 operation(s) through nesting; run `tools/spec uses booking/PaymentAccountDetailsModel`
