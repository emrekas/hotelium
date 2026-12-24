# finance/AccountingTransactionModel
type: object | 3 ops

## Fields
- timestamp (string(date-time), req) - Timestamp with time zone information, when the booking was done
- date (string(date), req) - The business date when the booking was done
- debitedAccount ([ExportAccountModel](ExportAccountModel.md), req)
- creditedAccount ([ExportAccountModel](ExportAccountModel.md), req)
- command (string, req) enum: PostCharge|PostPayment|MoveLineItem|PostPrepayment|PostToAccountsReceivables|PostPrepaymentVat|PostToLossOfAccountsReceivables|System - The type of business transaction which triggered the booking
- amount ([PreciseMonetaryValueModel](PreciseMonetaryValueModel.md), req)
- receipt ([ReceiptModel](ReceiptModel.md))
- entryNumber (string, req) [len 1..] - All transactions having the same number form one booking
- reference (string, req) - The reference for the transactions, reservation id for guest folios, folio id for external folios, property code for the house folio
- referenceType (string, req) enum: House|Guest|External|Booking - Does this transaction belong to a reservation, a house or an external folio
- entryGroupNumber (string, req) [len 1..] - All transactions triggered by the same business transaction share one group number

Nested in: [AccountingTransactionListModel](AccountingTransactionListModel.md), [FinanceAccountModel](FinanceAccountModel.md)
Reaches 3 operation(s) through nesting; run `tools/spec uses finance/AccountingTransactionModel`
