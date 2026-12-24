# finance/ExportGrossTransactionItemModel
type: object | 1 op

## Fields
- timestamp (string(date-time), req) - Timestamp with time zone information, when the booking was done
- date (string(date), req) - The business date when the booking was done
- debitedAccount ([ExportAccountModel](ExportAccountModel.md), req)
- creditedAccount ([ExportAccountModel](ExportAccountModel.md), req)
- command (string, req) enum: PostCharge|PostPayment|MoveLineItem|PostPrepayment|PostToAccountsReceivables|PostPrepaymentVat|PostToLossOfAccountsReceivables|System - The type of business transaction which triggered the booking
- currency (string, req) - The currency of the transaction
- grossAmount (number(double), req) - The gross amount being booked
- netAmount (number(double), req) - The net amount being booked
- taxes (array<[TaxAmountModel](TaxAmountModel.md)>, null) - The taxes which make up the difference between net and gross amount
- receipt ([ReceiptModel](ReceiptModel.md), req)
- sourceEntryNumber (string, req) [len 1..] - The original raw transaction entry number which got converted to these one or 2 lines.
- reference (string, req) - The reference for the transactions, reservation id for guest folios, booking id for booking folio, folio id for external folios, property code for the house folio
- referenceType (string, req) enum: House|Guest|External|Booking - Does this transaction belong to a reservation, a house or an external folio

Nested in: [ExportGrossTransactionListModel](ExportGrossTransactionListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses finance/ExportGrossTransactionItemModel`
