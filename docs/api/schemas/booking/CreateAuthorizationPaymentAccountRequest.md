# booking/CreateAuthorizationPaymentAccountRequest
type: object | 1 op

## Fields
- target ([PaymentAccountTargetModel](PaymentAccountTargetModel.md), req)
- transactionReference (string, req) [len 1..] - Reference to the original authorization transaction

Example: {"target":{"id":"KYKXKLWL","type":"Booking"},"transactionReference":"K9DTTJQD4HNG5S82"}

Used by (request): [BookingPayment-accountsBy-authorizationPost](../../ops/booking/BookingPayment-accountsBy-authorizationPost.md)
