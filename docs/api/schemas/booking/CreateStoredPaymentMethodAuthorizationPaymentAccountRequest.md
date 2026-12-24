# booking/CreateStoredPaymentMethodAuthorizationPaymentAccountRequest
type: object | 1 op

## Fields
- target ([PaymentAccountTargetModel](PaymentAccountTargetModel.md), req)
- payerReference (string, req) [len 1..] - Reference to uniquely identify the payer
- storedPaymentMethodId (string, req) [len 1..] - Reference to uniquely identify the stored recurring authorization, or LATEST to use the latest stored payment method for the given payerReference
- isVirtual (boolean) - Indicates if the payment account is a virtual credit card
- accountDetails ([PaymentAccountDetailsModel](PaymentAccountDetailsModel.md))

Example: {"accountDetails":{"accountHolder":"John Doe","accountNumber":"1111","expiryMonth":"8","expiryYear":"2018","payerEmail":"john@example.com","paymentMethod":"visa"},"isVirtual":false,"payerReference":"4c5b0e9d-819e-481f-bc32-85068267e641","storedPaymentMethodId":"K9DTTJQD4HNG5S82","target":{"id":"KYKXKLWL","type":"Booking"}}

Used by (request): [BookingPayment-accountsBy-stored-payment-methodPost](../../ops/booking/BookingPayment-accountsBy-stored-payment-methodPost.md)
