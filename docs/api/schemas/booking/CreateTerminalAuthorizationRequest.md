# booking/CreateTerminalAuthorizationRequest
type: object | 1 op

## Fields
- target ([AuthorizationTargetModel](AuthorizationTargetModel.md), req)
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- terminalId (string, req) [len 1..] - Terminal to be used for the authorization

Example: {"amount":{"amount":150,"currency":"EUR"},"target":{"id":"KYKXKLWL","propertyId":"MUC","type":"Booking"},"terminalId":"V400m-324689704"}

Used by (request): [BookingAuthorizationsBy-terminalPost](../../ops/booking/BookingAuthorizationsBy-terminalPost.md)
