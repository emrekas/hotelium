# GET /finance/v1/folios/{folioId}/payments/{paymentId}
FinanceFoliosByFolioIdPaymentsByPaymentIdGet | service: finance | tag: FolioPayments | kind: read
Summary: Get a payment by ID.
Get a payment by its ID
Auth: oauth2, any of scopes: folios.read, folios.manage, admin | fine-grained permission: core.folio_payments.read

## Parameters
- folioId (path, string, req)
- paymentId (path, string, req) - The payment ID.
- expand (query, array<string>, opt) enum: actions - List of all embedded resources that should be expanded in the response. Possible values are: actions. All other values will be silently ignored.

## Responses
200 Success. -> [FolioPaymentModel](../../schemas/finance/FolioPaymentModel.md)
- id (string, req) - Id of the payment. This is unique within one folio
- method (string, null) enum: Cash|BankTransfer|CreditCard|Invoice|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|PspCash|PspDebit|PspBanking|PspOpenInvoice|PspWallet|Representation|IDeal - The payment method
- amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- externalReference ([ExternalReference](../../schemas/finance/ExternalReference.md))
  - merchantReference (string, req) [len 1..] - The merchant reference ('order number')
  - pspReference (string, req) [len 1..] - The globally unique identifier of this payment in the reports of the payment service
- receipt (string, null) - Receipt for the payment
- paymentDate (string(date-time), req) - The date and time when the payment was created
- movedFrom ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - id (string, req) - Folio ID
  - debitor (string, null) - Name of the debitor - the one who will pay the bill
- movedTo ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - id (string, req) - Folio ID
  - debitor (string, null) - Name of the debitor - the one who will pay the bill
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
- actions (array<[ActionModel[PaymentAction,NotAllowedPaymentActionReason]](../../schemas/finance/ActionModel_PaymentAction_NotAllowedPaymentActionReason.md)>, null) - The list of actions for this payment
  - action (string, req) enum: Cancel|OnlineRefund|ManualRefund|FullOnlineRefund|ClassifyAsDeposit
  - isAllowed (boolean, req)
  - reasons (array<[ActionReasonModel[NotAllowedPaymentActionReason]](../../schemas/finance/ActionReasonModel_NotAllowedPaymentActionReason.md)>, null)
- businessDate (string(date), req) - The business date of the payment

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [FolioPaymentModel](../../schemas/finance/FolioPaymentModel.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md); paymentId <- [FinanceFoliosByFolioIdPaymentsBy-authorizationPost](FinanceFoliosByFolioIdPaymentsBy-authorizationPost.md), [FinanceFoliosByFolioIdPaymentsBy-linkPost](FinanceFoliosByFolioIdPaymentsBy-linkPost.md), [FinanceFoliosByFolioIdPaymentsPost](FinanceFoliosByFolioIdPaymentsPost.md)
