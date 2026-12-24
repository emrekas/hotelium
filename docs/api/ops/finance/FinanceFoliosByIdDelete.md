# DELETE /finance/v1/folios/{id}
FinanceFoliosByIdDelete | service: finance | tag: Folio | kind: destructive
Summary: Deletes a folio.
Deletes a folio. This cannot be undone.
You can delete a folio only if it's not a main folio,
and the folio is empty (it has no charges, allowance, payments or pending payments).
Requires 'allowed action': Delete.
Auth: oauth2, any of scopes: folios.manage, admin | fine-grained permission: core.folios.delete

## Parameters
- id (path, string, req) - The folio ID.

## Responses
204 Success.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
