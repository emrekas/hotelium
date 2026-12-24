# PUT /finance/v1/folio-actions/{folioId}/reopen
FinanceFolio-actionsByFolioIdReopenPut | service: finance | tag: FolioActions | kind: write
Summary: Reopens a folio.
Reopens a closed folio.
You can only reopen a folio if no invoice has been created for the folio.
Otherwise, use `invoice-actions/{invoiceId}/cancel` endpoint to cancel an invoice and reopen the folio.
Requires 'allowed action': Reopen.
Auth: oauth2, any of scopes: folios.manage, admin | fine-grained permission: core.folios.reopen

## Parameters
- folioId (path, string, req) - The folio ID.

## Responses
204 Success.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
