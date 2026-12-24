# booking/CreateTerminalPaymentAccountRequest
type: object | 1 op

## Fields
- target ([PaymentAccountTargetModel](PaymentAccountTargetModel.md), req)
- propertyId (string, req) - The id of the property which configuration (e.g. currency) is used to create payment account. For reservation payment accounts should match the reservation property.
- terminalId (string, req) [len 1..] - Terminal to be used for the payment account

Example: {"propertyId":"MUC","target":{"id":"KYKXKLWL","type":"Booking"},"terminalId":"V400m-324689704"}

Used by (request): [BookingPayment-accountsBy-terminalPost](../../ops/booking/BookingPayment-accountsBy-terminalPost.md)
