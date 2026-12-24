# finance/PayInvoiceRequest
type: object | 1 op

## Fields
- paymentMethod (string, req) enum: Cash|BankTransfer|CreditCard|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|Representation|IDeal - The payment method used for paying the invoice. Used for accounting.
- receipt (string, req) [len 1..] - The receipt for the payment. Each transaction in accounting has a receipt set.

Example: {"paymentMethod":"BankTransfer","receipt":"BANK-123456"}

Used by (request): [FinanceInvoice-actionsByIdPayPut](../../ops/finance/FinanceInvoice-actionsByIdPayPut.md)
