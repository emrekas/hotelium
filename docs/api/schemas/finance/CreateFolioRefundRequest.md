# finance/CreateFolioRefundRequest
type: object | 1 op

## Fields
- method (string, req) enum: Cash|BankTransfer|CreditCard|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|Representation|IDeal - The payment method the refund will be accounted to
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- receipt (string, null) - The receipt for the refund
- businessDate (string(date), null) - The business date of the refund. Defaults to the current date. In some cases you might want to post the refunds to the previous business date, this is only possible until 6 AM of the current day.
- reason (string, null) - The reason for payment refund

Example: {"amount":{"amount":10,"currency":"EUR"},"businessDate":"2026-11-17","method":"Cash","reason":"Refund for the cancelled service","receipt":"CSH-201824120003"}

Used by (request): [FinanceFoliosByFolioIdRefundsPost](../../ops/finance/FinanceFoliosByFolioIdRefundsPost.md)
