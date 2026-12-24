# booking/CreatePaymentAccountAuthorizationRequest
type: object | 1 op

## Fields
- target ([AuthorizationTargetModel](AuthorizationTargetModel.md), req)
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- accountOwner (string) enum: Guest|Booker - Account owner of the payment account, default is `Guest`. Will be ignored if PaymentAccountId is provided. - DEPRECATED: AccountOwner is deprecated, use PaymentAccountId instead. This field will be removed on May 15, 2026. From this date onwards, PaymentAccountId will be a required parameter.
- paymentAccountId (string, null) - Optional payment account id. If passed, it is verified that the provided payment account is available for the target. From Feb 15, 2026 onwards, PaymentAccountId will be a required parameter.

Example: {"accountOwner":"Guest","amount":{"amount":150,"currency":"EUR"},"paymentAccountId":"UBMFXUFH","target":{"id":"KYKXKLWL","propertyId":"MUC","type":"Booking"}}

Used by (request): [BookingAuthorizationsBy-payment-accountPost](../../ops/booking/BookingAuthorizationsBy-payment-accountPost.md)
