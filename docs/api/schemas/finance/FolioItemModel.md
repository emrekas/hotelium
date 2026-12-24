# finance/FolioItemModel
type: object | 1 op

## Fields
- id (string, req) - The id of the folio
- created (string(date-time), req) - Date of creation
- updated (string(date-time), req) - Date of update
- type (string) enum: House|Guest|External|Booking - The folio type
- debitor ([FolioDebitorModel](FolioDebitorModel.md))
- closingDate (string(date), null) - The date when the folio has been closed
- isMainFolio (boolean) - Set to `true` if this is the main folio for the reservation
- isEmpty (boolean) - Set to `true` if the folio has no unmoved [transitory] charges, unmoved payments, and allowances.
- reservation ([EmbeddedReservationModel](EmbeddedReservationModel.md))
- bookingId (string, null) - The id of the booking linked to this folio
- company ([EmbeddedCompanyModel](EmbeddedCompanyModel.md))
- balance ([MonetaryValueModel](MonetaryValueModel.md), req)
- checkedOutOnAccountsReceivable (boolean) - Set to true, if the folio has been checked out on accounts receivable
- folioWarnings (array<string>, null) enum: IncompleteBillingAddress|IncompleteBillingDetails|DepositNotInvoiced - Depending on the state of the folio, certain warnings are shown. This list includes all folio warnings.
- allowedActions (array<string>, null) enum: AddCharge|AddDepositItem|AddAllowance|AddCancellationFee|AddNoShowFee|AddPayment|AddRefund|CheckoutOnAr|Close|PostOpenCharges|CorrectFolio|ChangeAddress|ChangeAddressWithSimpleDebitor|Delete|Reopen|CreateInvoice|CreateAdvanceInvoice|CancelLastInvoice|CreateInvoiceWithSimpleDebitor|CreatePrepaymentNotice|CreateProFormaInvoice|CreateDepositReceipt|PreviewInvoice|CreateDepositInvoice - Depending on the state of the folio, certain actions are allowed or not. This list includes all actions you can perform on this folio.
- relatedInvoices (array<[EmbeddedInvoiceModel](EmbeddedInvoiceModel.md)>, null) - All invoices that have been created for this folio. This is only set on folios of type 'guest'
- status (string, req) enum: Open|Closed|ClosedWithInvoice - Status of the folio
- charges (array<[ChargeModel](ChargeModel.md)>, null) - The list of charges
- allowances (array<[AllowanceModel](AllowanceModel.md)>, null) - The list of allowances
- transitoryCharges (array<[TransitoryChargeModel](TransitoryChargeModel.md)>, null) - The list of transitory charges
- payments (array<[PaymentModel](PaymentModel.md)>, null) - The list of payments

Nested in: [FolioListModel](FolioListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses finance/FolioItemModel`
