# finance/PreviewInvoiceModel
type: object | 1 op

## Fields
- to ([InvoiceRecipientModel](InvoiceRecipientModel.md))
- createInvoiceAction (string, req) enum: CannotCreateInvoice|CreatesInvoice|CreatesInvoiceAndClosesFolio|CreatesArInvoiceAndClosesFolio - Describes what will happen, when you try to create an invoice with the folio in the state it is in now.
- createInvoiceWarning ([CreateInvoiceWarningModel](CreateInvoiceWarningModel.md))
- invoiceDate (string(date), req) - Date the invoice has been created
- folioId (string, req) - The folio this invoice was requested for
- from ([InvoiceSenderModel](InvoiceSenderModel.md), req)
- commercialInformation ([CommercialInfoModel](CommercialInfoModel.md), req)
- bankAccount ([BankAccountModel](BankAccountModel.md))
- paymentTerms (string, null) - Specification of the payment terms, as defined in the property
- lineItems ([InvoiceLineItemsModel](InvoiceLineItemsModel.md), req)
- payments (array<[InvoicePaymentModel](InvoicePaymentModel.md)>, null) - A list of all payments
- outstandingPayment ([MonetaryValueModel](MonetaryValueModel.md))
- taxDetails (array<[TaxDetailModel](TaxDetailModel.md)>, null) - The subtotal, displaying net and tax amount for each VAT type
- total ([MonetaryValueModel](MonetaryValueModel.md), req)
- stayInfo ([StayInfoModel](StayInfoModel.md))
- propertyId (string, req) - The ID of the property
- propertyCountryCode (string, req) [len 1..] - The country code of the property
- languageCode (string, req) [len 1..] - Language which was used to create the invoice
- company ([EmbeddedCompanyModel](EmbeddedCompanyModel.md))

Used by (response): [FinanceInvoicesPreviewGet](../../ops/finance/FinanceInvoicesPreviewGet.md)
