# booking/OfferFeeModel
type: object | 5 ops

## Fields
- id (string, req) - The fee id
- code (string, req) - The code for the fee
- name (string, req) [len 1..] - The name for the fee
- totalAmount ([AmountModel](AmountModel.md), req)

Nested in: [OfferModel](OfferModel.md), [ReservationStayOfferModel](ReservationStayOfferModel.md), [ServiceOfferModel](ServiceOfferModel.md)
Reaches 5 operation(s) through nesting; run `tools/spec uses booking/OfferFeeModel`
