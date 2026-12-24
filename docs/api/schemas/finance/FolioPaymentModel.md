# finance/FolioPaymentModel
type: object | 2 ops

## Fields
- id (string, req) - Id of the payment. This is unique within one folio
- method (string, null) enum: Cash|BankTransfer|CreditCard|Invoice|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|PspCash|PspDebit|PspBanking|PspOpenInvoice|PspWallet|Representation|IDeal - The payment method
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- externalReference ([ExternalReference](ExternalReference.md))
- receipt (string, null) - Receipt for the payment
- paymentDate (string(date-time), req) - The date and time when the payment was created
- movedFrom ([EmbeddedFolioModel](EmbeddedFolioModel.md))
- movedTo ([EmbeddedFolioModel](EmbeddedFolioModel.md))
- movedReason (string, null) - A reason why the move operation was performed
- sourcePaymentId (string, null) - A link to the original payment in case of splitting payments
- depositEntryId (string, null) - Id of the deposit entry this payment was classified as, if any
- status (string, req) enum: Pending|Success|Failure|Canceled - Status of the payment
- failureReason (string, null) - Human readable failure reason
- failureCode (string, null) enum: Failed|TimedOut - Machine-readable failure code
- type (string, req) enum: Custom|Terminal|PaymentAccount|Authorization|PaymentLink|PreAuthorization - Type of the payment
- expiresAt (string(date-time), null) - The date and time a payment link expires
- description (string, null) - Payment link description
- url (string, null) - Payment link url
- actions (array<[ActionModel[PaymentAction,NotAllowedPaymentActionReason]](ActionModel_PaymentAction_NotAllowedPaymentActionReason.md)>, null) - The list of actions for this payment
- businessDate (string(date), req) - The business date of the payment

Example: {"amount":{"amount":230,"currency":"EUR"},"businessDate":"1845-01-12","externalReference":{"merchantReference":"BLIPKWXP-1","pspReference":"8535063621298633"},"id":"C3Q890XZ","method":"Cash","paymentDate":"0001-01-01T00:00:00Z","status":"Success","type":"Custom"}

Used by (response): [FinanceFoliosByFolioIdPaymentsByPaymentIdGet](../../ops/finance/FinanceFoliosByFolioIdPaymentsByPaymentIdGet.md)
Nested in: [PaymentListModel](PaymentListModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/FolioPaymentModel`
