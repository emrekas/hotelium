# POST /booking/v1/authorizations/by-payment-account
BookingAuthorizationsBy-payment-accountPost | service: booking | tag: Authorization | kind: write
Summary: Creates authorization by using a previously created payment account
Auth: oauth2, any of scopes: authorizations.manage, admin | fine-grained permission: core.authorizations.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreatePaymentAccountAuthorizationRequest](../../schemas/booking/CreatePaymentAccountAuthorizationRequest.md)
- target ([AuthorizationTargetModel](../../schemas/booking/AuthorizationTargetModel.md), req)
  - type (string, req) enum: Booking|Reservation - Authorization target type
  - id (string, req) - Booking or reservation id
  - propertyId (string, req) - The id of the property the authorization is to be created for. When target is Reservation, the property must be the same the reservation.
- amount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- accountOwner (string) enum: Guest|Booker - Account owner of the payment account, default is `Guest`. Will be ignored if PaymentAccountId is provided. - DEPRECATED: AccountOwner is deprecated, use PaymentAccountId instead. This field will be removed on May 15, 2026. From this date onwards, PaymentAccountId will be a required parameter.
- paymentAccountId (string, null) - Optional payment account id. If passed, it is verified that the provided payment account is available for the target. From Feb 15, 2026 onwards, PaymentAccountId will be a required parameter.

## Responses
201 Authorization was created and will be processed -> [AuthorizationCreatedModel](../../schemas/booking/AuthorizationCreatedModel.md) [headers: Location]
- id (string, req) - Created authorization id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [AuthorizationCreatedModel](../../schemas/booking/AuthorizationCreatedModel.md), [CreatePaymentAccountAuthorizationRequest](../../schemas/booking/CreatePaymentAccountAuthorizationRequest.md) ; also used by: AuthorizationCreatedModel: [BookingAuthorizationsBy-authorizationPost](BookingAuthorizationsBy-authorizationPost.md), [BookingAuthorizationsBy-linkPost](BookingAuthorizationsBy-linkPost.md), [BookingAuthorizationsBy-terminalPost](BookingAuthorizationsBy-terminalPost.md)
