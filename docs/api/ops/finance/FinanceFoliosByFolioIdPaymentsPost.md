# POST /finance/v1/folios/{folioId}/payments
FinanceFoliosByFolioIdPaymentsPost | service: finance | tag: FolioPayments | kind: write
Summary: Trigger a custom payment for the folio.
A custom payment will not involve any automatic processing. This is best to be used for cash, cheque or voucher payments or payments that have
been processed by an external system and it should just be recorded in apaleo for accounting purposes.
Auth: oauth2, any of scopes: folios.manage, admin | fine-grained permission: core.folio_payments.create

## Parameters
- folioId (path, string, req)
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateCustomPaymentRequest](../../schemas/finance/CreateCustomPaymentRequest.md)
- method (string, req) enum: Cash|BankTransfer|CreditCard|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|Representation|IDeal - The payment method. Use 'CreditCard', if none of the specific credit cards types matches. 'Booking.com' only makes sense, if the property (hotel) configured Booking.com > Finance to be 'Payments by Booking.com'
- receipt (string, null) - The optional receipt you want to store for the payment. It defaults to the reservation or external folio id. This field is required if you are adding payment to the house account
- businessDate (string(date), null) - The business date of the payment. Defaults to the current date. In some cases you might want to post the payments to the previous business date, this is only possible until 6 AM of the current day.
- amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- paidCharges (array<[PaymentPaidChargesRequest](../../schemas/finance/PaymentPaidChargesRequest.md)>, null) - List of charges and amount being covered by this payment.
  - chargeId (string, req) - The ID of the charge being paid
  - amount (number(double), req) - The amount being covered with the payment. If not provided it is assumed that the payment is covering the full amount of the charge

## Responses
201 Payment was created and accounting was performed. -> [PaymentCreatedModel](../../schemas/finance/PaymentCreatedModel.md) [headers: Location]
- id (string, req)

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateCustomPaymentRequest](../../schemas/finance/CreateCustomPaymentRequest.md), [PaymentCreatedModel](../../schemas/finance/PaymentCreatedModel.md) ; also used by: PaymentCreatedModel: [FinanceFoliosByFolioIdPaymentsBy-authorizationPost](FinanceFoliosByFolioIdPaymentsBy-authorizationPost.md), [FinanceFoliosByFolioIdPaymentsBy-linkPost](FinanceFoliosByFolioIdPaymentsBy-linkPost.md), [FinanceFoliosByFolioIdPaymentsBy-payment-accountPost](FinanceFoliosByFolioIdPaymentsBy-payment-accountPost.md), [FinanceFoliosByFolioIdPaymentsBy-terminalPost](FinanceFoliosByFolioIdPaymentsBy-terminalPost.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md) ; feeds: [FinanceFolio-actionsByFolioIdMove-paymentsPut](FinanceFolio-actionsByFolioIdMove-paymentsPut.md), [FinanceFolio-actionsByFolioIdPaymentsByPaymentIdSplitPost](FinanceFolio-actionsByFolioIdPaymentsByPaymentIdSplitPost.md), [FinanceFoliosByFolioIdPaymentsByPaymentIdCancelPut](FinanceFoliosByFolioIdPaymentsByPaymentIdCancelPut.md), [FinanceFoliosByFolioIdPaymentsByPaymentIdGet](FinanceFoliosByFolioIdPaymentsByPaymentIdGet.md), [FinanceFoliosByFolioIdPaymentsByPaymentIdRefundsPost](FinanceFoliosByFolioIdPaymentsByPaymentIdRefundsPost.md)
