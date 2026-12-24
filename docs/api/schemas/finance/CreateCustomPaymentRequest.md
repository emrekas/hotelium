# finance/CreateCustomPaymentRequest
type: object | 1 op

## Fields
- method (string, req) enum: Cash|BankTransfer|CreditCard|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|Representation|IDeal - The payment method. Use 'CreditCard', if none of the specific credit cards types matches. 'Booking.com' only makes sense, if the property (hotel) configured Booking.com > Finance to be 'Payments by Booking.com'
- receipt (string, null) - The optional receipt you want to store for the payment. It defaults to the reservation or external folio id. This field is required if you are adding payment to the house account
- businessDate (string(date), null) - The business date of the payment. Defaults to the current date. In some cases you might want to post the payments to the previous business date, this is only possible until 6 AM of the current day.
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- paidCharges (array<[PaymentPaidChargesRequest](PaymentPaidChargesRequest.md)>, null) - List of charges and amount being covered by this payment.

Example: {"amount":{"amount":230,"currency":"EUR"},"method":"Cash","paidCharges":[{"amount":230,"chargeId":"BLIPKWXP-1-1-1"}],"receipt":"BLIPKWXP-1"}

Used by (request): [FinanceFoliosByFolioIdPaymentsPost](../../ops/finance/FinanceFoliosByFolioIdPaymentsPost.md)
