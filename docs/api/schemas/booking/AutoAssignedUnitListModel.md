# booking/AutoAssignedUnitListModel
type: object | 1 op

## Fields
- timeSlices (array<[AutoAssignedUnitItemModel](AutoAssignedUnitItemModel.md)>, req) - The list of time slices with the respective assigned unit

Example: {"timeSlices":[{"from":"2026-11-17T17:00:00+01:00","to":"2026-11-18T11:00:00+01:00","unit":{"description":"Double room","id":"MUC-JQI","name":"A.102","unitGroupId":"MUC-DBL"}},{"from":"2026-11-18T17:00:00+01:00","to":"2026-11-19T11:00:00+01:00","unit":{"description":"Single room","id":"MUC-MTA","name":"A.101","unitGroupId":"MUC-SGL"}}]}

Used by (response): [BookingReservation-actionsByIdAssign-unitPut](../../ops/booking/BookingReservation-actionsByIdAssign-unitPut.md)
