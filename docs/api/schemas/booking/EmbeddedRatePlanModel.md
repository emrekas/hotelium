# booking/EmbeddedRatePlanModel
type: object | 11 ops

## Fields
- id (string, req) - The rate plan id
- code (string, null) - The code for the rate plan that can be shown in reports and table views
- name (string, null) - The name for the rate plan
- description (string, null) - The description for the rate plan
- isSubjectToCityTax (boolean, req) - Whether the rate plan is subject to city tax or not

Nested in: [BlockItemModel](BlockItemModel.md), [BlockModel](BlockModel.md), [BookingReservationModel](BookingReservationModel.md), [GroupBlockModel](GroupBlockModel.md), [OfferModel](OfferModel.md), [ReservationItemModel](ReservationItemModel.md), [ReservationModel](ReservationModel.md), [ReservationStayOfferTimeSliceModel](ReservationStayOfferTimeSliceModel.md), [TimeSliceModel](TimeSliceModel.md)
Reaches 11 operation(s) through nesting; run `tools/spec uses booking/EmbeddedRatePlanModel`
