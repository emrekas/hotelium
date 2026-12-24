# booking/ActionModel[ReservationTimeSliceAction,NotAllowedReservationTimeSliceActionReason]
type: object | 2 ops

## Fields
- action (string, req) enum: Amend
- isAllowed (boolean, req)
- reasons (array<[ActionReasonModel[NotAllowedReservationTimeSliceActionReason]](ActionReasonModel_NotAllowedReservationTimeSliceActionReason.md)>, null)

Nested in: [TimeSliceModel](TimeSliceModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/ActionModel[ReservationTimeSliceAction,NotAllowedReservationTimeSliceActionReason]`
