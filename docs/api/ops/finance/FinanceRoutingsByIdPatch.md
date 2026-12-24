# PATCH /finance/v1/routings/{id}
FinanceRoutingsByIdPatch | service: finance | tag: Routing | kind: write
Summary: Modify a routing.
Here is the list of operations that are currently allowed:
- Replace Filter
- Replace DestinationFolio
Auth: oauth2, any of scopes: routings.manage, setup.manage, admin | fine-grained permission: core.routings.modify

## Parameters
- id (path, string, req) - The id of the routing.

## Request body (required): array<[Operation](../../schemas/finance/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 The routing was successfully modified.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/finance/Operation.md) ; also used by: Operation: [FinanceFoliosByIdPatch](FinanceFoliosByIdPatch.md) ; needs: id <- [FinanceRoutingsGet](FinanceRoutingsGet.md), [FinanceRoutingsPost](FinanceRoutingsPost.md)
