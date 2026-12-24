# GET /booking/v1/authorizations
BookingAuthorizationsGet | service: booking | tag: Authorization | kind: read
Summary: Returns a list of authorizations based on the query parameters
Auth: oauth2, any of scopes: authorizations.read, authorizations.manage, admin | fine-grained permission: core.authorizations.read

## Parameters
- propertyIds (query, array<string>, opt) - Filter result by requested properties
- bookingIds (query, array<string>, opt) - Filter result by requested booking ids. Returns authorizations that are related to the specified booking or booking reservations. Use in combination with the Apaleo.Api.Modules.Booking.Models.Authorization.AuthorizationListRequest.TargetTypes to get authorizations related only to bookings or to reservations.
- reservationIds (query, array<string>, opt) - Filter result by requested reservation ids
- status (query, array<string>, opt) enum: Pending|Success|Failure|Canceled|Expired|RefreshPending - Filter result by authorization status
- targetTypes (query, array<string>, opt) enum: Booking|Reservation - Filter by target types
- dateField (query, string, opt) enum: Creation|Modification|Expiration - Filter result by date and time attributes of authorization. Use in combination with the Apaleo.Api.Modules.Booking.Models.Authorization.AuthorizationListRequest.From and Apaleo.Api.Modules.Booking.Models.Authorization.AuthorizationListRequest.To attributes. All filters will check if the date specified by the filter type is between Apaleo.Api.Modules.Booking.Models.Authorization.AuthorizationListRequest.From (included) and Apaleo.Api.Modules.Booking.Models.Authorization.AuthorizationListRequest.To (excluded).
- from (query, string(date-time), opt) - The start of the time interval. When filtering by Apaleo.Api.Modules.Booking.Models.Authorization.AuthorizationListRequest.DateField, at least one of Apaleo.Api.Modules.Booking.Models.Authorization.AuthorizationListRequest.From and Apaleo.Api.Modules.Booking.Models.Authorization.AuthorizationListRequest.To has to be specified
- to (query, string(date-time), opt) - The end of the time interval, must be larger than Apaleo.Api.Modules.Booking.Models.Authorization.AuthorizationListRequest.From. When filtering by Apaleo.Api.Modules.Booking.Models.Authorization.AuthorizationListRequest.DateField, at least one of Apaleo.Api.Modules.Booking.Models.Authorization.AuthorizationListRequest.From and Apaleo.Api.Modules.Booking.Models.Authorization.AuthorizationListRequest.To has to be specified
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- sort (query, array<string>, opt) enum: created:asc|created:desc|updated:asc|updated:desc|expiresat:asc|expiresat:desc - List of all fields that can be used to sort the results. Possible values are: created:asc, created:desc, updated:asc, updated:desc, expiresat:asc, expiresat:desc. All other values will be silently ignored.
- expand (query, array<string>, opt) enum: actions|remainingBalance - List of all embedded resources that should be expanded in the response. Possible values are: actions, remainingBalance. All other values will be silently ignored.

## Responses
200 Successfully returned authorization list -> [AuthorizationListModel](../../schemas/booking/AuthorizationListModel.md)
- authorizations (array<[AuthorizationModel](../../schemas/booking/AuthorizationModel.md)>, req) - List of authorizations
  - id (string, req) - Authorization id
  - target ([AuthorizationTargetModel](../../schemas/booking/AuthorizationTargetModel.md), req)
  - created (string(date-time), req) - Date of creation
  - updated (string(date-time), req) - Date of last modification
  - externalReference ([ExternalAuthorizationReferenceModel](../../schemas/booking/ExternalAuthorizationReferenceModel.md))
  - amount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - remainingBalance ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md))
  - status (string, req) enum: Pending|Success|Failure|Canceled|Expired|RefreshPending - Status of the authorization
  - failureReason (string, null) - Human-readable failure reason
  - payerInteraction (string, req) enum: Terminal|PaymentAccount|Authorization|PaymentLink - Payer interaction of the authorization
  - expiresAt (string(date-time), null) - The date and time the authorization expires
  - paymentLinkUrl (string, null) - The URL to the payment link when authorization is created by payment link
  - actions (array<[ActionModel[AuthorizationAction,NotAllowedAuthorizationActionReason]](../../schemas/booking/ActionModel_AuthorizationAction_NotAllowedAuthorizationActionReason.md)>, null) - The list of actions for authorization
- count (integer(int64), req) - Total count of items
204 No authorizations found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [AuthorizationListModel](../../schemas/booking/AuthorizationListModel.md) ; feeds: [BookingAuthorization-actionsByAuthorizationIdCancelPut](BookingAuthorization-actionsByAuthorizationIdCancelPut.md), [BookingAuthorization-actionsByAuthorizationIdExpire-payment-linkPut](BookingAuthorization-actionsByAuthorizationIdExpire-payment-linkPut.md), [BookingAuthorization-actionsByAuthorizationIdRefreshPut](BookingAuthorization-actionsByAuthorizationIdRefreshPut.md), [BookingAuthorizationsByIdGet](BookingAuthorizationsByIdGet.md)
