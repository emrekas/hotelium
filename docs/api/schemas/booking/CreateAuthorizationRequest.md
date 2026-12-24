# booking/CreateAuthorizationRequest
type: object | 1 op

## Fields
- target ([AuthorizationTargetModel](AuthorizationTargetModel.md), req)
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- transactionReference (string, req) [len 1..] - Reference to the original authorization transaction

Example: {"amount":{"amount":150,"currency":"EUR"},"target":{"id":"KYKXKLWL","propertyId":"MUC","type":"Booking"},"transactionReference":"K9DTTJQD4HNG5S82"}

Used by (request): [BookingAuthorizationsBy-authorizationPost](../../ops/booking/BookingAuthorizationsBy-authorizationPost.md)
