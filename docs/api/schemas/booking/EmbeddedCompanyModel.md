# booking/EmbeddedCompanyModel
type: object | 4 ops

## Fields
- id (string, req) - The company ID
- code (string, null) - The code of the company
- name (string, null) - The name of the company
- canCheckOutOnAr (boolean, null) - Whether or not the company can check out on AR

Nested in: [BookingReservationModel](BookingReservationModel.md), [ReservationItemModel](ReservationItemModel.md), [ReservationModel](ReservationModel.md)
Reaches 4 operation(s) through nesting; run `tools/spec uses booking/EmbeddedCompanyModel`
