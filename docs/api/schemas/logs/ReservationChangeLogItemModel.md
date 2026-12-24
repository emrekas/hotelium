# logs/ReservationChangeLogItemModel
type: object | 1 op

## Fields
- reservationId (string, req) - The ID of the reservation
- eventType (string, req) enum: Created|Amended|CheckedIn|CheckedOut|Canceled|SetToNoShow|CityTaxAdded|CityTaxRemoved|UnitAssigned|UnitUnassigned|PaymentAccountSet|PaymentAccountRemoved|InvoiceStatusChanged|Changed|CheckInReverted|UnitLocked|UnitUnlocked|PickedUpFromBlock - The type of the operation
- changes (array<[ReservationChangeModel](ReservationChangeModel.md)>, null) - The list of changes
- clientId (string, req) [len 1..] - The ID of the client that triggered this event
- propertyId (string, req) - The ID of the property
- created (string(date-time), req) - Date and time when the operation has been executed
- subjectId (string, null) - The ID of the user that triggered this event

Nested in: [ReservationChangeLogListModel](ReservationChangeLogListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses logs/ReservationChangeLogItemModel`
