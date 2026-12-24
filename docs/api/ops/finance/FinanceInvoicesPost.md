# POST /finance/v1/invoices
FinanceInvoicesPost | service: finance | tag: Invoice | kind: write
Summary: Creates an invoice for one specific folio.
Creates an invoice for one specific folio. The invoice can only be created once.
The debitor needs to have name, city, postal code and country code, as these are required for invoices.
If the folio is not fully paid, this will check out the reservation on AR and create an invoice with outstanding payments.
Auth: oauth2, any of scopes: invoices.create, invoices.manage, admin | fine-grained permission: core.invoices.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateInvoiceRequest](../../schemas/finance/CreateInvoiceRequest.md)
- folioId (string, req) - The ID of the folio for which the invoice should be created.
- languageCode (string, req) - The language in which the invoice should be produced.

## Responses
201 The invoice was created successfully. -> [InvoiceCreatedModel](../../schemas/finance/InvoiceCreatedModel.md) [headers: Location]
- id (string, req) - The invoice id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateInvoiceRequest](../../schemas/finance/CreateInvoiceRequest.md), [InvoiceCreatedModel](../../schemas/finance/InvoiceCreatedModel.md) ; needs: body.folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md) ; feeds: [FinanceInvoice-actionsByIdCancelPut](FinanceInvoice-actionsByIdCancelPut.md), [FinanceInvoice-actionsByIdPayPut](FinanceInvoice-actionsByIdPayPut.md), [FinanceInvoicesByIdGet](FinanceInvoicesByIdGet.md), [FinanceInvoicesByIdPdfGet](FinanceInvoicesByIdPdfGet.md)
