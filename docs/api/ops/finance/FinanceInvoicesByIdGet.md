# GET /finance/v1/invoices/{id}
FinanceInvoicesByIdGet | service: finance | tag: Invoice | kind: read
Summary: Gets invoice data.
Gets invoice data by its ID. Only works for invoices that have already been created using POST /invoices.
Auth: oauth2, any of scopes: invoices.read, admin | fine-grained permission: core.invoices.read

## Parameters
- id (path, string, req) - The invoice ID.
- expand (query, array<string>, opt) enum: company - List of all embedded resources that should be expanded in the response. Possible values are: company. All other values will be silently ignored.

## Responses
200 Success. -> [InvoiceModel](../../schemas/finance/InvoiceModel.md)
- id (string, req) - Invoice identifier
- number (string, req) [len 1..] - Invoice number
- type (string, req) enum: Initial|Cancellation|Correction|Advance|AdvanceCancellation|AdvanceCorrection|Proforma|Deposit|DepositCancellation|DepositCorrection - Invoice type
- series (string, null) - Invoice number series
- to ([InvoiceRecipientModel](../../schemas/finance/InvoiceRecipientModel.md), req)
  - name (string, null)
  - address ([NonStrictAddressModel](../../schemas/finance/NonStrictAddressModel.md))
  - companyName (string, null)
  - companyTaxId (string, null)
  - reference (string, null)
  - personalTaxId (string, null)
- paymentSettled (boolean, req) - True, if this invoice had no outstanding payments or was settled.
- status (string, req) enum: FullyPaid|Unpaid|WrittenOff - Status of the invoice
- created (string(date-time), req) - Date of creation
- relatedInvoiceNumber (string, null) - If the invoice is related to another invoice, this field contains related invoice number For example, if the invoice has Cancellation type, this field contains the number of invoice which is being cancelled
- writeOffReason (string, null) - If the invoice was written-off, this field contains the reason why it was written-off
- cancellationReasonCode (string, null) enum: ChangeOfRecipientDetails|ChangeOfInvoiceRecipient|ChangeOfPaymentMethod|ChangeOfInvoiceTransactions|Other - If the invoice is a cancellation invoice, this field contains the code of the cancellation reason
- allowedActions (array<string>, null) enum: CorrectAddress|CorrectCharges|MarkAsPaid|Cancel|WriteOff - Depending on the state of the invoice, certain actions are allowed or not. This list includes all actions you can perform on this invoice.
- invoiceDate (string(date), req) - Date the invoice has been created
- folioId (string, req) - The folio this invoice was requested for
- from ([InvoiceSenderModel](../../schemas/finance/InvoiceSenderModel.md), req)
  - name (string, req) [len 1..]
  - address ([AddressModel](../../schemas/finance/AddressModel.md))
- commercialInformation ([CommercialInfoModel](../../schemas/finance/CommercialInfoModel.md), req)
  - registerEntry (string, req) [len 1..]
  - taxId (string, req) [len 1..]
  - managingDirectors (string, null)
- bankAccount ([BankAccountModel](../../schemas/finance/BankAccountModel.md))
  - iban (string, null)
  - bic (string, null)
  - bank (string, null)
- paymentTerms (string, null) - Specification of the payment terms, as defined in the property
- lineItems ([InvoiceLineItemsModel](../../schemas/finance/InvoiceLineItemsModel.md), req)
  - lineItems (array<[InvoiceLineItemModel](../../schemas/finance/InvoiceLineItemModel.md)>, null)
  - subTotal ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
- payments (array<[InvoicePaymentModel](../../schemas/finance/InvoicePaymentModel.md)>, null) - A list of all payments
  - id (string, req) - Id of the payment. This is unique within one folio.
  - method (string, req) enum: Cash|BankTransfer|CreditCard|Invoice|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|PspCash|PspDebit|PspBanking|PspOpenInvoice|PspWallet|Representation|IDeal - The Payment Method type.
  - methodName (string, req) [len 1..] - The Payment Method name translated in the requested language of the invoice
  - amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - paymentDate (string(date-time)) - The date when the payment was done
  - businessDate (string(date)) - The business date of the payment, can be different from the payment date for some payments posted after midnight and before 6AM.
- outstandingPayment ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md))
  - amount (number(double), req)
  - currency (string, req)
- taxDetails (array<[TaxDetailModel](../../schemas/finance/TaxDetailModel.md)>, null) - The subtotal, displaying net and tax amount for each VAT type
  - vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed
  - vatPercent (number(double), req)
  - net ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - tax ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
- total ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- stayInfo ([StayInfoModel](../../schemas/finance/StayInfoModel.md))
  - guestName (string, req) [len 1..] - Name of the primary guest
  - arrivalDate (string(date), req) - The arrival date
  - departureDate (string(date), req) - The departure date
  - reservationId (string, req) [len 1..] - ID of the reservation this invoice is for, if any.
  - roomNumber (string, null) - The last room number
- propertyId (string, req) - The ID of the property
- propertyCountryCode (string, req) [len 1..] - The country code of the property
- languageCode (string, req) [len 1..] - Language which was used to create the invoice
- company ([EmbeddedCompanyModel](../../schemas/finance/EmbeddedCompanyModel.md))
  - id (string, req) - The company ID
  - code (string, null) - The code of the company
  - name (string, null) - The name of the company
  - canCheckOutOnAr (boolean, null) - Whether or not the company can check out on AR

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [InvoiceModel](../../schemas/finance/InvoiceModel.md) ; needs: id <- [FinanceInvoicesGet](FinanceInvoicesGet.md), [FinanceInvoicesPost](FinanceInvoicesPost.md)
