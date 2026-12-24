# GET /finance/v1/folios/{folioId}/refunds/{refundId}
FinanceFoliosByFolioIdRefundsByRefundIdGet | service: finance | tag: FolioPayments | kind: read
Summary: Get a refund by ID.
Get a refund by its ID
Auth: oauth2, any of scopes: folios.read, folios.manage, admin | fine-grained permission: core.folio_refunds.read

## Parameters
- folioId (path, string, req)
- refundId (path, string, req) - The refund ID.

## Responses
200 Success. -> [RefundModel](../../schemas/finance/RefundModel.md)
- id (string, req) - Id of the refund
- method (string, req) enum: Cash|BankTransfer|CreditCard|Invoice|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|PspCash|PspDebit|PspBanking|PspOpenInvoice|PspWallet|Representation|IDeal - The payment method
- amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- externalReference ([ExternalReference](../../schemas/finance/ExternalReference.md))
  - merchantReference (string, req) [len 1..] - The merchant reference ('order number')
  - pspReference (string, req) [len 1..] - The globally unique identifier of this payment in the reports of the payment service
- receipt (string, null) - Receipt for the payment. For payments run through the apaleo payment services it is set to the pspReference
- refundDate (string(date-time), req) - The date when the refund was done
- sourcePaymentId (string, null) - A link to the payment that the refund was done for
- status (string, req) enum: Pending|Success|Failure|Canceled - Status of the refund
- failureReason (string, null)
- failureCode (string, null) enum: Failed|TimedOut
- movedFrom ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - id (string, req) - Folio ID
  - debitor (string, null) - Name of the debitor - the one who will pay the bill
- movedTo ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - id (string, req) - Folio ID
  - debitor (string, null) - Name of the debitor - the one who will pay the bill
- movedReason (string, null) - A reason why the move operation was performed
- businessDate (string(date), req) - The business date of the refund
- reason (string, null) - The reason for payment refund

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [RefundModel](../../schemas/finance/RefundModel.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md); refundId <- [FinanceFoliosByFolioIdPaymentsByPaymentIdRefundsPost](FinanceFoliosByFolioIdPaymentsByPaymentIdRefundsPost.md), [FinanceFoliosByFolioIdRefundsGet](FinanceFoliosByFolioIdRefundsGet.md), [FinanceFoliosByFolioIdRefundsPost](FinanceFoliosByFolioIdRefundsPost.md)
