# GET /finance/v1/invoices/{id}/pdf
FinanceInvoicesByIdPdfGet | service: finance | tag: Invoice | kind: read
Summary: Gets an invoice PDF file.
Gets an invoice PDF file by its ID. Only works for invoices that have already been created using POST /invoices.
Auth: oauth2, any of scopes: invoices.read, admin | fine-grained permission: core.invoices.read

## Parameters
- id (path, string, req) - The invoice ID.

## Responses
200 Success. -> file
204 Invoice is not yet rendered.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [FinanceInvoicesGet](FinanceInvoicesGet.md), [FinanceInvoicesPost](FinanceInvoicesPost.md)
