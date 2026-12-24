# finance/StayInfoModel
type: object | 2 ops

## Fields
- guestName (string, req) [len 1..] - Name of the primary guest
- arrivalDate (string(date), req) - The arrival date
- departureDate (string(date), req) - The departure date
- reservationId (string, req) [len 1..] - ID of the reservation this invoice is for, if any.
- roomNumber (string, null) - The last room number

Nested in: [InvoiceModel](InvoiceModel.md), [PreviewInvoiceModel](PreviewInvoiceModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/StayInfoModel`
