# PUT /booking/v1/authorization-actions/{authorizationId}/refresh
BookingAuthorization-actionsByAuthorizationIdRefreshPut | service: booking | tag: AuthorizationActions | kind: write
Summary: Updates the requested amount and extends the expiry date of the authorization
Allows to top up the authorization and renew expiry date. The top-up amount is specified in the payload and needs to be greater than the original amount.
If the amount specified is the same as the original one, the authorization is renewed and changes its expiry date.
If the amount specified is less than the original one, the authorization is adjusted down.
Auth: oauth2, any of scopes: authorizations.manage, admin | fine-grained permission: core.authorizations.modify

## Parameters
- authorizationId (path, string, req) - The identifier of the authorization

## Request body (required): [AuthorizationRefreshRequest](../../schemas/booking/AuthorizationRefreshRequest.md)
- amount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)

## Responses
202 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [AuthorizationRefreshRequest](../../schemas/booking/AuthorizationRefreshRequest.md) ; needs: authorizationId <- [BookingAuthorizationsBy-authorizationPost](BookingAuthorizationsBy-authorizationPost.md), [BookingAuthorizationsBy-linkPost](BookingAuthorizationsBy-linkPost.md), [BookingAuthorizationsGet](BookingAuthorizationsGet.md)
