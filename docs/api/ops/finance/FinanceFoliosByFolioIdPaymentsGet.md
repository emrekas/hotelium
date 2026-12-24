# GET /finance/v1/folios/{folioId}/payments
FinanceFoliosByFolioIdPaymentsGet | service: finance | tag: FolioPayments | kind: read
Summary: Get a list of payments.
Returns a list of all payments for this folio ordered by creation date, newest first
Auth: oauth2, any of scopes: folios.read, folios.manage, admin | fine-grained permission: core.folio_payments.read

## Parameters
- folioId (path, string, req)
- statusCodes (query, array<string>, opt) enum: Pending|Success|Failure|Canceled - Filter payments by one or more status.
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- expand (query, array<string>, opt) enum: actions - List of all embedded resources that should be expanded in the response. Possible values are: actions. All other values will be silently ignored.

## Responses
200 Success. -> [PaymentListModel](../../schemas/finance/PaymentListModel.md)
- payments (array<[FolioPaymentModel](../../schemas/finance/FolioPaymentModel.md)>, req) - List of payments
  - id (string, req) - Id of the payment. This is unique within one folio
  - method (string, null) enum: Cash|BankTransfer|CreditCard|Invoice|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|PspCash|PspDebit|PspBanking|PspOpenInvoice|PspWallet|Representation|IDeal - The payment method
  - amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - externalReference ([ExternalReference](../../schemas/finance/ExternalReference.md))
  - receipt (string, null) - Receipt for the payment
  - paymentDate (string(date-time), req) - The date and time when the payment was created
  - movedFrom ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - movedTo ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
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
  - businessDate (string(date), req) - The business date of the payment
- count (integer(int64), req) - Total count of items
204 No payments could be found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [PaymentListModel](../../schemas/finance/PaymentListModel.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
