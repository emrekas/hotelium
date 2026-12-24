# PUT /finance/v1/folio-actions/{folioId}/close
FinanceFolio-actionsByFolioIdClosePut | service: finance | tag: FolioActions | kind: write
Summary: Closes a folio.
Mark a folio as closed to prevent adding charges and payments. This action cannot be undone,
and is only possible if the balance is 0.
Requires 'allowed action': Close.
Auth: oauth2, any of scopes: folios.manage, admin | fine-grained permission: core.folios.close

## Parameters
- folioId (path, string, req) - The folio ID.

## Responses
204 Success.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
