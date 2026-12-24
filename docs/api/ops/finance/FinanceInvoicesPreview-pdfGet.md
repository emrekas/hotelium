# GET /finance/v1/invoices/preview-pdf
FinanceInvoicesPreview-pdfGet | service: finance | tag: Invoice | kind: read
Summary: Gets a preview invoice PDF for one specific folio.
Gets a preview invoice PDF for one specific folio.
Auth: oauth2, any of scopes: invoices.read, admin | fine-grained permission: core.invoices.read

## Parameters
- languageCode (query, string, req) - The language in which the invoice should be produced.
- folioId (query, string, req) - The ID of the folio for which the invoice should be created.

## Responses
200 Success. -> file

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
