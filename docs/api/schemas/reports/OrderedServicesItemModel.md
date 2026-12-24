# reports/OrderedServicesItemModel
type: object | 1 op

## Fields
- id (string, req) - The service id
- code (string, req) - The code for the service
- name (string, req) [len 1..] - The name for the service
- serviceDate (string(date), req) - The date this service is delivered
- count (integer(int32), req) - The count of services ordered
- guest ([OrderedServicesGuestModel](OrderedServicesGuestModel.md))
- reservation ([OrderedServicesReservationModel](OrderedServicesReservationModel.md), req)
- unit ([OrderedServicesUnitModel](OrderedServicesUnitModel.md))
- unitGroup ([OrderedServicesUnitGroupModel](OrderedServicesUnitGroupModel.md), req)

Nested in: [OrderedServicesListModel](OrderedServicesListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses reports/OrderedServicesItemModel`
