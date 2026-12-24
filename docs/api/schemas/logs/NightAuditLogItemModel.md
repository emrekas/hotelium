# logs/NightAuditLogItemModel
type: object | 1 op

## Fields
- ended (string(date-time), req) - Date and time when the night audit ended
- setReservationsToNoShow (boolean, req) - Night audit settings - whether reservations were set to no-show
- status (string, req) enum: InProgress|Success|Failure - The status of the night audit
- failureCode (string, null) enum: None|ProcessNoShowsFailed|ProcessFoliosFailed|ProcessOccupiedUnitsFailed|Unknown - Failure code of the night audit
- failureReason (string, null) - Why the night audit failed
- reservationIdsSetToNoShow (array<string>, null) - List of reservations that were set to no-show
- propertyId (string, req) - The ID of the property
- created (string(date-time), req) - Date and time when the operation has been executed
- subjectId (string, null) - The ID of the user that triggered this event

Nested in: [NightAuditLogListModel](NightAuditLogListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses logs/NightAuditLogItemModel`
