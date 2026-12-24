# booking/OfferNoShowFeeModel
type: object | 3 ops

## Fields
- code (string, req) - The code of the no-show policy applied
- name (string, req) [len 1..] - The name of the no-show policy applied
- description (string, req) [len 1..] - The description of the no-show policy applied
- fee ([MonetaryValueModel](MonetaryValueModel.md), req)

Nested in: [OfferModel](OfferModel.md), [ReservationStayOfferModel](ReservationStayOfferModel.md)
Reaches 3 operation(s) through nesting; run `tools/spec uses booking/OfferNoShowFeeModel`
