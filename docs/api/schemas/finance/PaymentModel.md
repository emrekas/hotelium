# finance/PaymentModel
type: object | 2 ops

## Fields
- id (string, req) - Id of the payment. This is unique within one folio.
- method (string, req) enum: Cash|BankTransfer|CreditCard|Invoice|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|PspCash|PspDebit|PspBanking|PspOpenInvoice|PspWallet|Representation|IDeal - The Payment Method.
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- externalReference ([ExternalReference](ExternalReference.md))
- receipt (string, null) - Receipt for the payment. For payments done by the payment service provider integration, this is the same as the pspReference.
- paymentDate (string(date-time)) - The date when the payment was done
- movedFrom ([EmbeddedFolioModel](EmbeddedFolioModel.md))
- movedTo ([EmbeddedFolioModel](EmbeddedFolioModel.md))
- movedReason (string, null) - A reason why move operation was performed
- sourcePaymentId (string, null) - A link to the original payment in case of splitting payments
- depositEntryId (string, null) - Id of the deposit entry this payment was classified as, if any
- businessDate (string(date), req) - The business date of the payment

Example: {"amount":{"amount":230,"currency":"EUR"},"businessDate":"2021-05-22","externalReference":{"merchantReference":"BLIPKWXP-1","pspReference":"8535063621298633"},"id":"C3Q890XZ","method":"Cash","paymentDate":"0001-01-01T00:00:00Z"}

Nested in: [FolioItemModel](FolioItemModel.md), [FolioModel](FolioModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/PaymentModel`
