# booking/OfferCancellationFeeModel
type: object | 3 ops

## Fields
- code (string, req) - The code of the cancellation policy applied
- name (string, req) [len 1..] - The name of the cancellation policy applied
- description (string, req) [len 1..] - The description of the cancellation policy applied
- dueDateTime (string(date-time), req) - The date and time the cancellation fee will be due. After that time this fee will be charged in case of cancellation
- fee ([MonetaryValueModel](MonetaryValueModel.md), req)

Nested in: [OfferModel](OfferModel.md), [ReservationStayOfferModel](ReservationStayOfferModel.md)
Reaches 3 operation(s) through nesting; run `tools/spec uses booking/OfferCancellationFeeModel`
