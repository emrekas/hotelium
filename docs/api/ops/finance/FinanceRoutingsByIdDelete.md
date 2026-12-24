# DELETE /finance/v1/routings/{id}
FinanceRoutingsByIdDelete | service: finance | tag: Routing | kind: destructive
Summary: Delete a routing.
Use this call to delete a routing.
Auth: oauth2, any of scopes: routings.manage, setup.manage, admin | fine-grained permission: core.routings.delete

## Parameters
- id (path, string, req) - The id of the routing.

## Responses
204 Deletion of the routing was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [FinanceRoutingsGet](FinanceRoutingsGet.md), [FinanceRoutingsPost](FinanceRoutingsPost.md)
