# booking/ReservationNoShowFeeModel
type: object | 4 ops

## Fields
- id (string, req) - The id of the no-show policy applied
- code (string, req) - The code of the no-show policy applied
- name (string, req) [len 1..] - The name of the no-show policy applied
- description (string, req) [len 1..] - The description of the no-show policy applied
- fee ([MonetaryValueModel](MonetaryValueModel.md), req)

Nested in: [BookingReservationModel](BookingReservationModel.md), [ReservationItemModel](ReservationItemModel.md), [ReservationModel](ReservationModel.md)
Reaches 4 operation(s) through nesting; run `tools/spec uses booking/ReservationNoShowFeeModel`
