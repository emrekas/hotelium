# booking/ReservationStayOfferTimeSliceModel
type: object | 1 op

## Fields
- from (string(date-time), req) - The start date and time for this time slice
- to (string(date-time), req) - The end date and time for this time slice
- ratePlan ([EmbeddedRatePlanModel](EmbeddedRatePlanModel.md), req)
- unitGroup ([OfferUnitGroupModel](OfferUnitGroupModel.md), req)
- baseAmount ([AmountModel](AmountModel.md), req)
- totalGrossAmount ([MonetaryValueModel](MonetaryValueModel.md), req)
- includedServices (array<[ReservationStayOfferServiceModel](ReservationStayOfferServiceModel.md)>, null) - The breakdown for services included in the offer

Nested in: [ReservationStayOfferModel](ReservationStayOfferModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses booking/ReservationStayOfferTimeSliceModel`
