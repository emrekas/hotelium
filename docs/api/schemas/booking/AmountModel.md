# booking/AmountModel
type: object | 12 ops

## Fields
- grossAmount (number(double), req)
- netAmount (number(double), req)
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed
- vatPercent (number(double), req)
- currency (string, req)

Example: {"currency":"USD","grossAmount":107,"netAmount":100,"vatPercent":7,"vatType":"Reduced"}

Nested in: [BlockTimeSliceModel](BlockTimeSliceModel.md), [OfferCityTaxItemModel](OfferCityTaxItemModel.md), [OfferFeeModel](OfferFeeModel.md), [OfferServiceModel](OfferServiceModel.md), [OfferTimeSliceModel](OfferTimeSliceModel.md), [ReservationServiceItemModel](ReservationServiceItemModel.md), [ReservationServiceModel](ReservationServiceModel.md), [ReservationStayOfferServiceModel](ReservationStayOfferServiceModel.md), [ReservationStayOfferTimeSliceModel](ReservationStayOfferTimeSliceModel.md), [ServiceDateItemModel](ServiceDateItemModel.md), +3 more
Reaches 12 operation(s) through nesting; run `tools/spec uses booking/AmountModel`
