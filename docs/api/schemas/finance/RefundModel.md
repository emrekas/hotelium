# finance/RefundModel
type: object | 2 ops

## Fields
- id (string, req) - Id of the refund
- method (string, req) enum: Cash|BankTransfer|CreditCard|Invoice|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|PspCash|PspDebit|PspBanking|PspOpenInvoice|PspWallet|Representation|IDeal - The payment method
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- externalReference ([ExternalReference](ExternalReference.md))
- receipt (string, null) - Receipt for the payment. For payments run through the apaleo payment services it is set to the pspReference
- refundDate (string(date-time), req) - The date when the refund was done
- sourcePaymentId (string, null) - A link to the payment that the refund was done for
- status (string, req) enum: Pending|Success|Failure|Canceled - Status of the refund
- failureReason (string, null)
- failureCode (string, null) enum: Failed|TimedOut
- movedFrom ([EmbeddedFolioModel](EmbeddedFolioModel.md))
- movedTo ([EmbeddedFolioModel](EmbeddedFolioModel.md))
- movedReason (string, null) - A reason why the move operation was performed
- businessDate (string(date), req) - The business date of the refund
- reason (string, null) - The reason for payment refund

Example: {"amount":{"amount":150,"currency":"EUR"},"businessDate":"2026-11-17","externalReference":{"merchantReference":"JDKLKDS-1","pspReference":"091283918312"},"id":"KDSF86SF","method":"CreditCard","reason":"Refund for the cancelled service","refundDate":"2026-11-17T12:03:50.5150601+01:00","status":"Pending"}

Used by (response): [FinanceFoliosByFolioIdRefundsByRefundIdGet](../../ops/finance/FinanceFoliosByFolioIdRefundsByRefundIdGet.md)
Nested in: [RefundListModel](RefundListModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/RefundModel`
