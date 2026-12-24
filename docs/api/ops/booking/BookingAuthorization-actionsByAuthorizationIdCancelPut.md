# PUT /booking/v1/authorization-actions/{authorizationId}/cancel
BookingAuthorization-actionsByAuthorizationIdCancelPut | service: booking | tag: AuthorizationActions | kind: destructive
Summary: Cancels the authorization
Auth: oauth2, any of scopes: authorizations.manage, admin | fine-grained permission: core.authorizations.modify

## Parameters
- authorizationId (path, string, req) - The identifier of the authorization

## Responses
204 Success

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: authorizationId <- [BookingAuthorizationsBy-authorizationPost](BookingAuthorizationsBy-authorizationPost.md), [BookingAuthorizationsBy-linkPost](BookingAuthorizationsBy-linkPost.md), [BookingAuthorizationsGet](BookingAuthorizationsGet.md)
