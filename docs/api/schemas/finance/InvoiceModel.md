# finance/InvoiceModel
type: object | 1 op

## Fields
- id (string, req) - Invoice identifier
- number (string, req) [len 1..] - Invoice number
- type (string, req) enum: Initial|Cancellation|Correction|Advance|AdvanceCancellation|AdvanceCorrection|Proforma|Deposit|DepositCancellation|DepositCorrection - Invoice type
- series (string, null) - Invoice number series
- to ([InvoiceRecipientModel](InvoiceRecipientModel.md), req)
- paymentSettled (boolean, req) - True, if this invoice had no outstanding payments or was settled.
- status (string, req) enum: FullyPaid|Unpaid|WrittenOff - Status of the invoice
- created (string(date-time), req) - Date of creation
- relatedInvoiceNumber (string, null) - If the invoice is related to another invoice, this field contains related invoice number For example, if the invoice has Cancellation type, this field contains the number of invoice which is being cancelled
- writeOffReason (string, null) - If the invoice was written-off, this field contains the reason why it was written-off
- cancellationReasonCode (string, null) enum: ChangeOfRecipientDetails|ChangeOfInvoiceRecipient|ChangeOfPaymentMethod|ChangeOfInvoiceTransactions|Other - If the invoice is a cancellation invoice, this field contains the code of the cancellation reason
- allowedActions (array<string>, null) enum: CorrectAddress|CorrectCharges|MarkAsPaid|Cancel|WriteOff - Depending on the state of the invoice, certain actions are allowed or not. This list includes all actions you can perform on this invoice.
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

Used by (response): [FinanceInvoicesByIdGet](../../ops/finance/FinanceInvoicesByIdGet.md)
