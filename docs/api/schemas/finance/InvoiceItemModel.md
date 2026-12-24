# finance/InvoiceItemModel
type: object | 1 op

## Fields
- id (string, req) - Invoice identifier
- number (string, req) [len 1..] - Invoice number
- type (string, req) enum: Initial|Cancellation|Correction|Advance|AdvanceCancellation|AdvanceCorrection|Proforma|Deposit|DepositCancellation|DepositCorrection - Invoice type
- series (string, null) - Invoice number series
- languageCode (string, req) - Language which was used to create the invoice
- folioId (string, req) - The folio for this invoice
- reservationId (string, null) - The reservation for this invoice
- bookingId (string, null) - The booking for this invoice
- propertyId (string, req) - The ID of the property
- relatedInvoiceNumber (string, null) - If the invoice is related to another invoice, this field contains related invoice number For example, if the invoice has Cancellation type, this field contains the number of invoice which is being cancelled
- writeOffReason (string, null) - If the invoice was written-off, this field contains the reason why it was written-off
- cancellationReasonCode (string, null) enum: ChangeOfRecipientDetails|ChangeOfInvoiceRecipient|ChangeOfPaymentMethod|ChangeOfInvoiceTransactions|Other - If the invoice is a cancellation invoice, this field contains the code of the cancellation reason
- subTotal ([MonetaryValueModel](MonetaryValueModel.md), req)
- outstandingPayment ([MonetaryValueModel](MonetaryValueModel.md))
- paymentSettled (boolean, req) - True, if this invoice had no outstanding payments or was settled.
- status (string, req) enum: FullyPaid|Unpaid|WrittenOff - Status of the invoice
- created (string(date-time), req) - Date of creation
- guestName (string, null) - Name of the guest
- guestCompany (string, null) - Company the guest specified
- allowedActions (array<string>, null) enum: CorrectAddress|CorrectCharges|MarkAsPaid|Cancel|WriteOff - Depending on the state of the invoice, certain actions are allowed or not. This list includes all actions you can perform on this invoice.
- company ([EmbeddedCompanyModel](EmbeddedCompanyModel.md))

Nested in: [InvoiceListModel](InvoiceListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses finance/InvoiceItemModel`
