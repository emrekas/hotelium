# HEAD /finance/v1/folios/{id}
FinanceFoliosByIdHead | service: finance | tag: Folio | kind: read
Summary: Check if the folio exists.
Check if the folio exists.
Auth: oauth2, any of scopes: folios.read, folios.manage, admin | fine-grained permission: core.folios.read

## Parameters
- id (path, string, req)

## Responses
200 The folio exists.

## Errors
standard: 400 401 403 404 499 500 503 (see ../../errors.md)

Related: needs: id <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
