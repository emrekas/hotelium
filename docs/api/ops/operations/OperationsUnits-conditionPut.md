# PUT /operations/v1/units-condition
OperationsUnits-conditionPut | service: operations | tag: Operations | kind: write
Summary: Change the condition of a unit
Auth: oauth2, any of scopes: operations.change-room-state, admin | fine-grained permission: core.unit_condition.modify

## Request body (required): [ReplaceUnitConditionListModel](../../schemas/operations/ReplaceUnitConditionListModel.md)
- unitsConditions (array<[ReplaceUnitConditionModel](../../schemas/operations/ReplaceUnitConditionModel.md)>, req)
  - id (string, req)
  - condition (string, req) enum: Clean|CleanToBeInspected|Dirty

## Responses
204 The unit condition has been updated

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [ReplaceUnitConditionListModel](../../schemas/operations/ReplaceUnitConditionListModel.md)
