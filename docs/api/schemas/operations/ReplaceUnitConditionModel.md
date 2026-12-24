# operations/ReplaceUnitConditionModel
type: object | 1 op

## Fields
- id (string, req)
- condition (string, req) enum: Clean|CleanToBeInspected|Dirty

Example: {"condition":"Clean","id":"UNI-EXA"}

Nested in: [ReplaceUnitConditionListModel](ReplaceUnitConditionListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses operations/ReplaceUnitConditionModel`
