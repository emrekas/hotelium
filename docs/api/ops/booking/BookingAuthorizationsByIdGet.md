# GET /booking/v1/authorizations/{id}
BookingAuthorizationsByIdGet | service: booking | tag: Authorization | kind: read
Summary: Returns a single authorization by ID
Auth: oauth2, any of scopes: authorizations.read, authorizations.manage, admin | fine-grained permission: core.authorizations.read

## Parameters
- id (path, string, req) - The identifier of the authorization
- expand (query, array<string>, opt) enum: actions - List of all embedded resources that should be expanded in the response. Possible values are: actions. All other values will be silently ignored.

## Responses
200 Successfully returned authorization -> [AuthorizationModel](../../schemas/booking/AuthorizationModel.md)
- id (string, req) - Authorization id
- target ([AuthorizationTargetModel](../../schemas/booking/AuthorizationTargetModel.md), req)
  - type (string, req) enum: Booking|Reservation - Authorization target type
  - id (string, req) - Booking or reservation id
  - propertyId (string, req) - The id of the property the authorization is to be created for. When target is Reservation, the property must be the same the reservation.
- created (string(date-time), req) - Date of creation
- updated (string(date-time), req) - Date of last modification
- externalReference ([ExternalAuthorizationReferenceModel](../../schemas/booking/ExternalAuthorizationReferenceModel.md))
  - paymentTransactionId (string, req) [len 1..] - Identifies the payment authorization in the Payment Transaction API
- amount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- remainingBalance ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md))
  - amount (number(double), req)
  - currency (string, req)
- status (string, req) enum: Pending|Success|Failure|Canceled|Expired|RefreshPending - Status of the authorization
- failureReason (string, null) - Human-readable failure reason
- payerInteraction (string, req) enum: Terminal|PaymentAccount|Authorization|PaymentLink - Payer interaction of the authorization
- expiresAt (string(date-time), null) - The date and time the authorization expires
- paymentLinkUrl (string, null) - The URL to the payment link when authorization is created by payment link
- actions (array<[ActionModel[AuthorizationAction,NotAllowedAuthorizationActionReason]](../../schemas/booking/ActionModel_AuthorizationAction_NotAllowedAuthorizationActionReason.md)>, null) - The list of actions for authorization
  - action (string, req) enum: Cancel|Refresh|ExpirePaymentLink
  - isAllowed (boolean, req)
  - reasons (array<[ActionReasonModel[NotAllowedAuthorizationActionReason]](../../schemas/booking/ActionReasonModel_NotAllowedAuthorizationActionReason.md)>, null)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [AuthorizationModel](../../schemas/booking/AuthorizationModel.md) ; needs: id <- [BookingAuthorizationsBy-authorizationPost](BookingAuthorizationsBy-authorizationPost.md), [BookingAuthorizationsBy-linkPost](BookingAuthorizationsBy-linkPost.md), [BookingAuthorizationsGet](BookingAuthorizationsGet.md)
