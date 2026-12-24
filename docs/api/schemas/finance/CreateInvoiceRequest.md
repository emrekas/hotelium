# finance/CreateInvoiceRequest
type: object | 1 op

## Fields
- folioId (string, req) - The ID of the folio for which the invoice should be created.
- languageCode (string, req) - The language in which the invoice should be produced.

Example: {"folioId":"HBCXQZ-1","languageCode":"en"}

Used by (request): [FinanceInvoicesPost](../../ops/finance/FinanceInvoicesPost.md)
