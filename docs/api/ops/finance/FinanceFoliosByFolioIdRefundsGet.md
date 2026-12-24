# GET /finance/v1/folios/{folioId}/refunds
FinanceFoliosByFolioIdRefundsGet | service: finance | tag: FolioPayments | kind: read
Summary: Get a list of refunds.
Returns a list of all refunds for this folio ordered by creation date, newest first
Auth: oauth2, any of scopes: folios.read, folios.manage, admin | fine-grained permission: core.folio_refunds.read

## Parameters
- folioId (path, string, req)
- statusCodes (query, array<string>, opt) enum: Pending|Success|Failure|Canceled - Filter refunds by one or more status
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Success. -> [RefundListModel](../../schemas/finance/RefundListModel.md)
- refunds (array<[RefundModel](../../schemas/finance/RefundModel.md)>, req) - List of refunds
  - id (string, req) - Id of the refund
  - method (string, req) enum: Cash|BankTransfer|CreditCard|Invoice|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|PspCash|PspDebit|PspBanking|PspOpenInvoice|PspWallet|Representation|IDeal - The payment method
  - amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - externalReference ([ExternalReference](../../schemas/finance/ExternalReference.md))
  - receipt (string, null) - Receipt for the payment. For payments run through the apaleo payment services it is set to the pspReference
  - refundDate (string(date-time), req) - The date when the refund was done
  - sourcePaymentId (string, null) - A link to the payment that the refund was done for
  - status (string, req) enum: Pending|Success|Failure|Canceled - Status of the refund
  - failureReason (string, null)
  - failureCode (string, null) enum: Failed|TimedOut
  - movedFrom ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - movedTo ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - movedReason (string, null) - A reason why the move operation was performed
  - businessDate (string(date), req) - The business date of the refund
  - reason (string, null) - The reason for payment refund
- count (integer(int64), req) - Total count of items
204 No refunds could be found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [RefundListModel](../../schemas/finance/RefundListModel.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md) ; feeds: [FinanceFoliosByFolioIdRefundsByRefundIdGet](FinanceFoliosByFolioIdRefundsByRefundIdGet.md)
