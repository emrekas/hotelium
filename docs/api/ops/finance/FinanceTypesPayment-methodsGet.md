# GET /finance/v1/types/payment-methods
FinanceTypesPayment-methodsGet | service: finance | tag: Types | kind: read
Summary: Returns a list of all supported payment methods.
Returns a list of all supported payment methods.
Auth: none declared | fine-grained permission: core.types.read

## Responses
200 Success. -> [PaymentMethodListModel](../../schemas/finance/PaymentMethodListModel.md)
- paymentMethods (array<string>, req) enum: Cash|BankTransfer|CreditCard|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|Representation|IDeal - List of supported payment methods.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [PaymentMethodListModel](../../schemas/finance/PaymentMethodListModel.md)
