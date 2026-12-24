# booking/AutoAssignedUnitItemModel
type: object | 1 op

## Fields
- unit ([EmbeddedUnitModel](EmbeddedUnitModel.md), req)
- from (string(date-time), req) - The start date and time for this time slice
- to (string(date-time), req) - The end date and time for this time slice

Nested in: [AutoAssignedUnitListModel](AutoAssignedUnitListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses booking/AutoAssignedUnitItemModel`
