# reports/OrderedServicesReservationModel
type: object | 1 op

## Fields
- id (string, req) - Reservation id
- arrival (string(date-time), req) - Date of arrival
- departure (string(date-time), req) - Date of departure
- persons (integer(int32), req) - Number of persons

Nested in: [OrderedServicesItemModel](OrderedServicesItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses reports/OrderedServicesReservationModel`
