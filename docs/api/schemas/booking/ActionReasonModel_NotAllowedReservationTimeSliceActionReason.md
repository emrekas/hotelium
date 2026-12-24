# booking/ActionReasonModel[NotAllowedReservationTimeSliceActionReason]
type: object | 2 ops

## Fields
- code (string, req) enum: AmendNotAllowedWhenTimeSliceIsInThePast|AmendNotAllowedWhenTimeSliceIsAlreadyPosted|AmendNotAllowedForReservationInFinalStatus|AmendNotAllowedWhenMainFolioIsClosedOrClosing
- message (string, req) [len 1..]

Nested in: [ActionModel[ReservationTimeSliceAction,NotAllowedReservationTimeSliceActionReason]](ActionModel_ReservationTimeSliceAction_NotAllowedReservationTimeSliceActionReason.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/ActionReasonModel[NotAllowedReservationTimeSliceActionReason]`
