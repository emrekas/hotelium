# POST /booking/v1/authorizations/by-authorization
BookingAuthorizationsBy-authorizationPost | service: booking | tag: Authorization | kind: write
Summary: Creates the authorization based on an existing pre-authorization created prior directly with the payment service provider
Creates the authorization based on an existing pre-authorization created prior directly with the payment service provider. For the pre-authorization, please ensure to set the respective metadata
in the original authorization request. The flow type has to be set to BlockNHold. For more information, please refer to the documentation of how to do an authorization hold for future charges.
Auth: oauth2, any of scopes: authorizations.manage, admin | fine-grained permission: core.authorizations.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateAuthorizationRequest](../../schemas/booking/CreateAuthorizationRequest.md)
- target ([AuthorizationTargetModel](../../schemas/booking/AuthorizationTargetModel.md), req)
  - type (string, req) enum: Booking|Reservation - Authorization target type
  - id (string, req) - Booking or reservation id
  - propertyId (string, req) - The id of the property the authorization is to be created for. When target is Reservation, the property must be the same the reservation.
- amount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- transactionReference (string, req) [len 1..] - Reference to the original authorization transaction

## Responses
201 Authorization was created and will be processed -> [AuthorizationCreatedModel](../../schemas/booking/AuthorizationCreatedModel.md) [headers: Location]
- id (string, req) - Created authorization id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [AuthorizationCreatedModel](../../schemas/booking/AuthorizationCreatedModel.md), [CreateAuthorizationRequest](../../schemas/booking/CreateAuthorizationRequest.md) ; also used by: AuthorizationCreatedModel: [BookingAuthorizationsBy-linkPost](BookingAuthorizationsBy-linkPost.md), [BookingAuthorizationsBy-payment-accountPost](BookingAuthorizationsBy-payment-accountPost.md), [BookingAuthorizationsBy-terminalPost](BookingAuthorizationsBy-terminalPost.md) ; feeds: [BookingAuthorization-actionsByAuthorizationIdCancelPut](BookingAuthorization-actionsByAuthorizationIdCancelPut.md), [BookingAuthorization-actionsByAuthorizationIdExpire-payment-linkPut](BookingAuthorization-actionsByAuthorizationIdExpire-payment-linkPut.md), [BookingAuthorization-actionsByAuthorizationIdRefreshPut](BookingAuthorization-actionsByAuthorizationIdRefreshPut.md), [BookingAuthorizationsByIdGet](BookingAuthorizationsByIdGet.md)
