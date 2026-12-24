# booking/ReservationCancellationFeeModel
type: object | 4 ops

## Fields
- id (string, req) - The id of the cancellation policy applied
- code (string, req) - The code of the cancellation policy applied
- name (string, req) [len 1..] - The name of the cancellation policy applied
- description (string, req) [len 1..] - The description of the cancellation policy applied
- dueDateTime (string(date-time), req) - The date and time the cancellation fee will be due. After that time this fee will be charged in case of cancellation
- fee ([MonetaryValueModel](MonetaryValueModel.md), req)

Nested in: [BookingReservationModel](BookingReservationModel.md), [ReservationItemModel](ReservationItemModel.md), [ReservationModel](ReservationModel.md)
Reaches 4 operation(s) through nesting; run `tools/spec uses booking/ReservationCancellationFeeModel`
