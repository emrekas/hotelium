# finance/CancelInvoiceRequest
type: object | 1 op

## Fields
- reasonCode (string, req) enum: ChangeOfRecipientDetails|ChangeOfInvoiceRecipient|ChangeOfPaymentMethod|ChangeOfInvoiceTransactions|Other - The code of the reason why the invoice is cancelled.

Example: {"reasonCode":"ChangeOfRecipientDetails"}

Used by (request): [FinanceInvoice-actionsByIdCancelPut](../../ops/finance/FinanceInvoice-actionsByIdCancelPut.md)
