# POST /booking/v1/authorizations/by-link
BookingAuthorizationsBy-linkPost | service: booking | tag: Authorization | kind: write
Summary: Creates a link to a payment form that allows guests to complete the authorization
Auth: oauth2, any of scopes: authorizations.manage, admin | fine-grained permission: core.authorizations.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreatePaymentLinkAuthorizationRequest](../../schemas/booking/CreatePaymentLinkAuthorizationRequest.md)
- target ([AuthorizationTargetModel](../../schemas/booking/AuthorizationTargetModel.md), req)
  - type (string, req) enum: Booking|Reservation - Authorization target type
  - id (string, req) - Booking or reservation id
  - propertyId (string, req) - The id of the property the authorization is to be created for. When target is Reservation, the property must be the same the reservation.
- expiresAt (string(date-time), req) - The date that the link expires
- countryCode (string, req) - The payer's country code
- description (string, null) [len ..280] - Authorization description. It will be shown on the payment form of the link
- payerEmail (string, null) - The email address of the payer or cardholder. It can be used to verify the identity of the payer and allow to catch a fraudulent usage of the payment account if the email address does not match the one on file at the bank
- returnUrl (string, null) [len ..8000, pattern ^https?:\/\/[^\s/$.?#].[^\s]*$] - Website URL used for redirection after payment is completed using the payment link.
- amount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)

## Responses
201 Authorization was created and will be processed -> [AuthorizationCreatedModel](../../schemas/booking/AuthorizationCreatedModel.md) [headers: Location]
- id (string, req) - Created authorization id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [AuthorizationCreatedModel](../../schemas/booking/AuthorizationCreatedModel.md), [CreatePaymentLinkAuthorizationRequest](../../schemas/booking/CreatePaymentLinkAuthorizationRequest.md) ; also used by: AuthorizationCreatedModel: [BookingAuthorizationsBy-authorizationPost](BookingAuthorizationsBy-authorizationPost.md), [BookingAuthorizationsBy-payment-accountPost](BookingAuthorizationsBy-payment-accountPost.md), [BookingAuthorizationsBy-terminalPost](BookingAuthorizationsBy-terminalPost.md) ; feeds: [BookingAuthorization-actionsByAuthorizationIdCancelPut](BookingAuthorization-actionsByAuthorizationIdCancelPut.md), [BookingAuthorization-actionsByAuthorizationIdExpire-payment-linkPut](BookingAuthorization-actionsByAuthorizationIdExpire-payment-linkPut.md), [BookingAuthorization-actionsByAuthorizationIdRefreshPut](BookingAuthorization-actionsByAuthorizationIdRefreshPut.md), [BookingAuthorizationsByIdGet](BookingAuthorizationsByIdGet.md)
