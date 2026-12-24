# finance/PendingPaymentModel
type: object | 1 op

## Fields
- id (string, req) - Id of the payment task.
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- terminalId (string, null) - The terminal used for the payment.

Example: {"amount":{"amount":228,"currency":"EUR"},"id":"HESOYAM","terminalId":"T400"}

Nested in: [FolioModel](FolioModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses finance/PendingPaymentModel`
