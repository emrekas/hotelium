# PUT /finance/v1/invoice-actions/{id}/pay
FinanceInvoice-actionsByIdPayPut | service: finance | tag: InvoiceAction | kind: write
Summary: Marks an invoice as paid.
Settles the invoice, if the invoice has an amount to be paid (total != 0).
Auth: oauth2, any of scopes: invoices.manage, admin | fine-grained permission: core.invoice_actions.pay

## Parameters
- id (path, string, req) - The invoice ID

## Request body (required): [PayInvoiceRequest](../../schemas/finance/PayInvoiceRequest.md)
- paymentMethod (string, req) enum: Cash|BankTransfer|CreditCard|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|Representation|IDeal - The payment method used for paying the invoice. Used for accounting.
- receipt (string, req) [len 1..] - The receipt for the payment. Each transaction in accounting has a receipt set.

## Responses
204 Invoice marked as paid.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [PayInvoiceRequest](../../schemas/finance/PayInvoiceRequest.md) ; needs: id <- [FinanceInvoicesGet](FinanceInvoicesGet.md), [FinanceInvoicesPost](FinanceInvoicesPost.md)
