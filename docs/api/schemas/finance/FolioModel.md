# finance/FolioModel
type: object | 1 op

## Fields
- id (string, req) - The id of the folio
- created (string(date-time), req) - Date of creation
- updated (string(date-time), req) - Date of update
- type (string) enum: House|Guest|External|Booking - The folio type
- debitor ([FolioDebitorModel](FolioDebitorModel.md))
- closingDate (string(date), null) - The date when the folio has been closed
- reservation ([EmbeddedReservationModel](EmbeddedReservationModel.md))
- bookingId (string, null) - The id of the booking linked to this folio
- company ([EmbeddedCompanyModel](EmbeddedCompanyModel.md))
- property ([EmbeddedPropertyModel](EmbeddedPropertyModel.md), req)
- charges (array<[ChargeModel](ChargeModel.md)>, null) - The list of charges
- transitoryCharges (array<[TransitoryChargeModel](TransitoryChargeModel.md)>, null) - The list of charges
- payments (array<[PaymentModel](PaymentModel.md)>, null) - The list of payments - DEPRECATED: This field will be removed on July 3rd 2020. Use GET /finance/v1/folios/{folioId}/payments or GET /finance/v1/folios/{folioId}/refunds instead.
- pendingPayments (array<[PendingPaymentModel](PendingPaymentModel.md)>, null) - The list of pending payments - DEPRECATED: This field will be removed on July 3rd 2020. Use GET /finance/v1/folios/{folioId}/payments instead.
- allowances (array<[AllowanceModel](AllowanceModel.md)>, null) - The list of allowances
- balance ([MonetaryValueModel](MonetaryValueModel.md), req)
- checkedOutOnAccountsReceivable (boolean) - Set to `true`, if the folio has been checked out on accounts receivable. If you create an invoice from this folio, it will display the outstanding payments
- isMainFolio (boolean) - Set to `true` if this is a main folio for the reservation
- isEmpty (boolean) - Set to `true` if the folio has no unmoved [transitory] charges, unmoved payments, and allowances.
- relatedFolios (array<[EmbeddedFolioModel](EmbeddedFolioModel.md)>, null) - All folios that are related to this folio. Either because they belong to the same reservation/booking or charges were moved/routed between them. It is only set on folios of type 'guest', 'booking', and 'external'.
- relatedInvoices (array<[EmbeddedInvoiceModel](EmbeddedInvoiceModel.md)>, null) - All invoices that have been created for this folio. This is only set on folios of type 'guest'
- folioWarnings (array<string>, null) enum: IncompleteBillingAddress|IncompleteBillingDetails|DepositNotInvoiced - Depending on the state of the folio, certain warnings are shown. This list includes all folio warnings.
- allowedActions (array<string>, null) enum: AddCharge|AddDepositItem|AddAllowance|AddCancellationFee|AddNoShowFee|AddPayment|AddRefund|CheckoutOnAr|Close|PostOpenCharges|CorrectFolio|ChangeAddress|ChangeAddressWithSimpleDebitor|Delete|Reopen|CreateInvoice|CreateAdvanceInvoice|CancelLastInvoice|CreateInvoiceWithSimpleDebitor|CreatePrepaymentNotice|CreateProFormaInvoice|CreateDepositReceipt|PreviewInvoice|CreateDepositInvoice - Depending on the state of the folio, certain actions are allowed or not. This list includes all actions you can perform on this folio.
- allowedPayment (number(double)) - The maximum payment that can be posted on this folio
- maximumAllowance (number(double)) - The maximum allowance (gross) that can be posted on this folio
- status (string, req) enum: Open|Closed|ClosedWithInvoice - Status of the folio

Used by (response): [FinanceFoliosByIdGet](../../ops/finance/FinanceFoliosByIdGet.md)
