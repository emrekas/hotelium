# logs/FolioChangeLogItemModel
type: object | 1 op

## Fields
- folioId (string, req) - The ID of the folio
- eventType (string, req) enum: Created|ChargePosted|TransitoryChargePosted|AllowancePosted|PaymentPosted|ChargeMovedFromFolio|TransitoryChargeMovedFromFolio|PaymentMovedFromFolio|ChargeMovedToFolio|TransitoryChargeMovedToFolio|PaymentMovedToFolio|Closed|Reopened|Deleted|DebitorChanged|AllowanceMovedFromFolio|AllowanceMovedToFolio|RefundPosted|RefundMovedFromFolio|RefundMovedToFolio|InvoiceCreated|InvoiceCanceled|InvoicePaid|ChargesChanged|PaymentAdded|PaymentFailed|PaymentCanceled|RefundAdded|RefundFailed|InvoiceWrittenOff|DepositItemAdded|DepositItemChanged|DepositItemDeleted|InvoiceFailed - The type of the operation
- relatedEntityId (string, null) - The ID of related entity, if there is any (e.g. the ID of the charge posted)
- relatedEntityDescription (string, null) - The description of related entity, if there is any (e.g. the name of the charge posted or the payment method)
- amount ([MonetaryValueModel](MonetaryValueModel.md))
- clientId (string, req) [len 1..] - The ID of the client that triggered this event
- serviceDate (string(date), null) - The date the service is expected to be provided
- propertyId (string, req) - The ID of the property
- created (string(date-time), req) - Date and time when the operation has been executed
- subjectId (string, null) - The ID of the user that triggered this event

Nested in: [FolioChangeLogListModel](FolioChangeLogListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses logs/FolioChangeLogItemModel`
