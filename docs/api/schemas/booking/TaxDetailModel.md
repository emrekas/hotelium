# booking/TaxDetailModel
type: object | 4 ops

## Fields
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed
- vatPercent (number(double), req)
- net ([MonetaryValueModel](MonetaryValueModel.md), req)
- tax ([MonetaryValueModel](MonetaryValueModel.md), req)

Nested in: [OfferModel](OfferModel.md), [ReservationModel](ReservationModel.md), [ReservationStayOfferModel](ReservationStayOfferModel.md)
Reaches 4 operation(s) through nesting; run `tools/spec uses booking/TaxDetailModel`
