# GET /finance/v1/invoices
FinanceInvoicesGet | service: finance | tag: Invoice | kind: read
Summary: Gets the list of all invoices (the metadata only, not the files).
Gets the list of all invoices (the metadata only, not the files).
Auth: oauth2, any of scopes: invoices.read, admin | fine-grained permission: core.invoices.read

## Parameters
- number (query, string, opt) - The invoice number
- status (query, string, opt) enum: FullyPaid|Unpaid|WrittenOff - Filter by invoice status
- checkedOutOnAccountsReceivable (query, boolean, opt) - If set to `true`, only return invoices with an open balance (AR) Otherwise, returns all.
- outstandingPaymentFilter (query, array<string>, opt) - Filter for the outstanding balance for invoices You can provide an array of string expressions which all need to apply. Each expression has the form of 'OPERATION_VALUE' where VALUE needs to be of the valid format of the property type and OPERATION can be: 'eq' for equals 'neq' for not equals 'lt' for less than 'gt' for greater than 'lte' for less than or equals 'gte' for greater than or equals For instance 'eq_5' would mean the value should equal 5 'lte_7' would mean the value should be less than or equal to 7
- dateFilter (query, array<string>, opt) - Filter by invoice date You can provide an array of string expressions which all need to apply. Each expression has the form of 'OPERATION_VALUE' where VALUE needs to be of the valid format of the property type and OPERATION can be: 'eq' for equals 'neq' for not equals 'lt' for less than 'gt' for greater than 'lte' for less than or equals 'gte' for greater than or equals For instance 'eq_5' would mean the value should equal 5 'lte_7' would mean the value should be less than or equal to 7
- propertyIds (query, array<string>, opt) - Filter by property IDs
- reservationIds (query, array<string>, opt) - Filter by reservation IDs
- bookingIds (query, array<string>, opt) - Filter by booking IDs
- folioIds (query, array<string>, opt) - Filter by folio IDs
- nameSearch (query, string, opt) - Find invoices for a recipient name or company. Provide at least three characters.
- paymentSettled (query, boolean, opt) - If set to `true`, returns only invoices having no outstanding payments or marked as settled. If set to `false`, returns only invoices with outstanding payment and not marked as settled. If not set, returns all invoices. - DEPRECATED: This field will be removed at 25.06.2022. Use filtering by `Status` instead
- companyIds (query, array<string>, opt) - Filter by company IDs
- recipientType (query, string, opt) enum: Person|Company - If nothing is set, invoices addressed both companies and individuals will be returned. If set to `Person`, invoices that addressed to individuals will be returned. If set to `Company`, invoice that addressed to companies will be returned.
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- expand (query, array<string>, opt) enum: allowedActions|company - List of all embedded resources that should be expanded in the response. Possible values are: allowedActions, company. All other values will be silently ignored.

## Responses
200 Success. -> [InvoiceListModel](../../schemas/finance/InvoiceListModel.md)
- invoices (array<[InvoiceItemModel](../../schemas/finance/InvoiceItemModel.md)>, req) - List of invoices.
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
  - subTotal ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - outstandingPayment ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md))
  - paymentSettled (boolean, req) - True, if this invoice had no outstanding payments or was settled.
  - status (string, req) enum: FullyPaid|Unpaid|WrittenOff - Status of the invoice
  - created (string(date-time), req) - Date of creation
  - guestName (string, null) - Name of the guest
  - guestCompany (string, null) - Company the guest specified
  - allowedActions (array<string>, null) enum: CorrectAddress|CorrectCharges|MarkAsPaid|Cancel|WriteOff - Depending on the state of the invoice, certain actions are allowed or not. This list includes all actions you can perform on this invoice.
  - company ([EmbeddedCompanyModel](../../schemas/finance/EmbeddedCompanyModel.md))
- count (integer(int64), req) - Total count of items
204 No invoices found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [InvoiceListModel](../../schemas/finance/InvoiceListModel.md) ; feeds: [FinanceInvoice-actionsByIdCancelPut](FinanceInvoice-actionsByIdCancelPut.md), [FinanceInvoice-actionsByIdPayPut](FinanceInvoice-actionsByIdPayPut.md), [FinanceInvoicesByIdGet](FinanceInvoicesByIdGet.md), [FinanceInvoicesByIdPdfGet](FinanceInvoicesByIdPdfGet.md)
