# reports/InvoiceModel
type: object | 1 op

## Fields
- number (string, null) - Invoice number
- date (string(date), req) - Date the invoice has been created
- subTotal ([MonetaryValueModel](MonetaryValueModel.md), req)
- outstandingPayment ([MonetaryValueModel](MonetaryValueModel.md))
- taxDetails (array<[TaxDetailModel](TaxDetailModel.md)>, null) - The subtotal, displaying net and tax amount for each VAT type

Nested in: [CompaniesVatReportItemModel](CompaniesVatReportItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses reports/InvoiceModel`
