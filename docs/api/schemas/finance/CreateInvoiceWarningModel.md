# finance/CreateInvoiceWarningModel
type: object | 1 op
A warning about what would fail if you would try to create an invoice with the current folio.

## Fields
- type (string, req) enum: InvoiceAlreadyExists|NotAllChargesPosted|DebitorDetailsMissing|InvoiceHasPendingPayments|NoCompanyFound|CompanyCannotCheckOutOnAr|IsHouseFolio|CannotCreateCompanyInvoiceForExternal|CheckOutOnArIsNotAllowed|IsEmptyFolio|CashPaymentLimitExceeded|FolioState - The general classification of the warning, why an invoice would not be created if you would try to create it for the current folio.
- message (string, null) - Optionally, additional information about the warning

Nested in: [PreviewInvoiceModel](PreviewInvoiceModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses finance/CreateInvoiceWarningModel`
