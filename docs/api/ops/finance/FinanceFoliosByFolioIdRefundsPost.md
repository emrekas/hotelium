# POST /finance/v1/folios/{folioId}/refunds
FinanceFoliosByFolioIdRefundsPost | service: finance | tag: FolioPayments | kind: write
Summary: Trigger a refund for the folio.
Trigger a generic refund for the folio. The refund will be processed asynchronously. Use the location header to poll for the status of the refund.
As long as a refund is pending it reduces the amount of allowed refunds for the folio. The refund times out after 60 minutes automatically
Auth: oauth2, any of scopes: folios.manage, admin | fine-grained permission: core.folio_refunds.create

## Parameters
- folioId (path, string, req)
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateFolioRefundRequest](../../schemas/finance/CreateFolioRefundRequest.md)
- method (string, req) enum: Cash|BankTransfer|CreditCard|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|Representation|IDeal - The payment method the refund will be accounted to
- amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- receipt (string, null) - The receipt for the refund
- businessDate (string(date), null) - The business date of the refund. Defaults to the current date. In some cases you might want to post the refunds to the previous business date, this is only possible until 6 AM of the current day.
- reason (string, null) - The reason for payment refund

## Responses
201 Refund was created and will be processed. -> [RefundCreatedModel](../../schemas/finance/RefundCreatedModel.md) [headers: Location]
- id (string, req)

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateFolioRefundRequest](../../schemas/finance/CreateFolioRefundRequest.md), [RefundCreatedModel](../../schemas/finance/RefundCreatedModel.md) ; also used by: RefundCreatedModel: [FinanceFoliosByFolioIdPaymentsByPaymentIdRefundsPost](FinanceFoliosByFolioIdPaymentsByPaymentIdRefundsPost.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md) ; feeds: [FinanceFoliosByFolioIdRefundsByRefundIdGet](FinanceFoliosByFolioIdRefundsByRefundIdGet.md)
