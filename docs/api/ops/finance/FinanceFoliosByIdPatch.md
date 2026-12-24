# PATCH /finance/v1/folios/{id}
FinanceFoliosByIdPatch | service: finance | tag: Folio | kind: write
Summary: Allows to modify certain properties of a folio
Here is the list of operations that are currently allowed:
- Replace debitor (for guest folios only)
- Add a company (not for house folios)
- Replace/remove a company (not for house folios)
Auth: oauth2, any of scopes: folios.manage, admin | fine-grained permission: core.folios.modify

## Parameters
- id (path, string, req) - The folio ID.

## Request body (required): array<[Operation](../../schemas/finance/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 The folio was successfully modified.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/finance/Operation.md) ; also used by: Operation: [FinanceRoutingsByIdPatch](FinanceRoutingsByIdPatch.md) ; needs: id <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
