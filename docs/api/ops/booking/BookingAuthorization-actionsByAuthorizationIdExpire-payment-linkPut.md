# PUT /booking/v1/authorization-actions/{authorizationId}/expire-payment-link
BookingAuthorization-actionsByAuthorizationIdExpire-payment-linkPut | service: booking | tag: AuthorizationActions | kind: write
Summary: Expires the pending payment link with the payment provider and updates the status to Expired
Auth: oauth2, any of scopes: authorizations.manage, admin | fine-grained permission: core.authorizations.modify

## Parameters
- authorizationId (path, string, req) - The identifier of the authorization

## Responses
204 Success

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: authorizationId <- [BookingAuthorizationsBy-authorizationPost](BookingAuthorizationsBy-authorizationPost.md), [BookingAuthorizationsBy-linkPost](BookingAuthorizationsBy-linkPost.md), [BookingAuthorizationsGet](BookingAuthorizationsGet.md)
