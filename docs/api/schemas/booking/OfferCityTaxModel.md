# booking/OfferCityTaxModel
type: object | 3 ops

## Fields
- id (string, req) - The id of the city tax
- code (string, req) - The code of the city tax
- name (string, req) [len 1..] - The name for the city tax
- totalGrossAmount ([MonetaryValueModel](MonetaryValueModel.md), req)
- dates (array<[OfferCityTaxItemModel](OfferCityTaxItemModel.md)>, req) - Split per day for the city tax

Nested in: [OfferModel](OfferModel.md), [ReservationStayOfferModel](ReservationStayOfferModel.md)
Reaches 3 operation(s) through nesting; run `tools/spec uses booking/OfferCityTaxModel`
