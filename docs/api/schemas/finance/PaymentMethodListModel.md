# finance/PaymentMethodListModel
type: object | 1 op

## Fields
- paymentMethods (array<string>, req) enum: Cash|BankTransfer|CreditCard|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|Representation|IDeal - List of supported payment methods.

Example: {"paymentMethods":["Cash","BankTransfer","CreditCard","Amex","VisaCredit","VisaDebit","MasterCard","MasterCardDebit","Maestro","GiroCard","DiscoverCard","Diners","Jcb","BookingCom","VPay","PayPal","Postcard","Reka","Twint","Lunchcheck","Voucher","ChinaUnionPay","Other","Cheque","Airbnb","HolidayCheck","Representation","IDeal"]}

Used by (response): [FinanceTypesPayment-methodsGet](../../ops/finance/FinanceTypesPayment-methodsGet.md)
