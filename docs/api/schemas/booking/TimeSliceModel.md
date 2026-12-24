# booking/TimeSliceModel
type: object | 2 ops

## Fields
- from (string(date-time), req) - The start date and time for this time slice
- to (string(date-time), req) - The end date and time for this time slice
- serviceDate (string(date), req) - The service date for this time slice
- ratePlan ([EmbeddedRatePlanModel](EmbeddedRatePlanModel.md), req)
- unitGroup ([EmbeddedUnitGroupModel](EmbeddedUnitGroupModel.md), req)
- unit ([EmbeddedUnitModel](EmbeddedUnitModel.md))
- baseAmount ([AmountModel](AmountModel.md), req)
- totalGrossAmount ([MonetaryValueModel](MonetaryValueModel.md), req)
- includedServices (array<[ReservationServiceModel](ReservationServiceModel.md)>, null) - The list of services included in the rate plan (package elements)
- actions (array<[ActionModel[ReservationTimeSliceAction,NotAllowedReservationTimeSliceActionReason]](ActionModel_ReservationTimeSliceAction_NotAllowedReservationTimeSliceActionReason.md)>, null) - The list of actions allowed for this time slice

Nested in: [ReservationItemModel](ReservationItemModel.md), [ReservationModel](ReservationModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/TimeSliceModel`
