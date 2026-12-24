# finance/InvoicePaymentModel
type: object | 2 ops

## Fields
- id (string, req) - Id of the payment. This is unique within one folio.
- method (string, req) enum: Cash|BankTransfer|CreditCard|Invoice|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|PspCash|PspDebit|PspBanking|PspOpenInvoice|PspWallet|Representation|IDeal - The Payment Method type.
- methodName (string, req) [len 1..] - The Payment Method name translated in the requested language of the invoice
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- paymentDate (string(date-time)) - The date when the payment was done
- businessDate (string(date)) - The business date of the payment, can be different from the payment date for some payments posted after midnight and before 6AM.

Example: {"amount":{"amount":230,"currency":"EUR"},"businessDate":"1984-06-07","id":"C3Q890XZ","method":"BankTransfer","methodName":"Banküberweisung","paymentDate":"2026-11-17T11:03:50.5150601+01:00"}

Nested in: [InvoiceModel](InvoiceModel.md), [PreviewInvoiceModel](PreviewInvoiceModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/InvoicePaymentModel`
