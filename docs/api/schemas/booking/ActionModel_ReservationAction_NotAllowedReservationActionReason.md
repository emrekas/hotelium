# booking/ActionModel[ReservationAction,NotAllowedReservationActionReason]
type: object | 2 ops

## Fields
- action (string, req) enum: CheckIn|CheckOut|Cancel|AmendTimeSlices|AmendArrival|AmendDeparture|NoShow|AssignUnit|UnassignUnit|RemoveCityTax|AddCityTax|RemoveService|AddService|CheckInRevert|LockUnit|UnlockUnit|NoShowRevert
- isAllowed (boolean, req)
- reasons (array<[ActionReasonModel[NotAllowedReservationActionReason]](ActionReasonModel_NotAllowedReservationActionReason.md)>, null)

Nested in: [ReservationItemModel](ReservationItemModel.md), [ReservationModel](ReservationModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/ActionModel[ReservationAction,NotAllowedReservationActionReason]`
