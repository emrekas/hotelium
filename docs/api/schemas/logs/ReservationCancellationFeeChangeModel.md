# logs/ReservationCancellationFeeChangeModel
type: object | 1 op

## Fields
- dueDateTime (string(date-time), null) - The date and time the cancellation fee will be due. After that time this fee will be charged in case of cancellation
- fee ([MonetaryValueModel](MonetaryValueModel.md))

Nested in: [ReservationAddedChangeModel](ReservationAddedChangeModel.md), [ReservationChangedChangeModel](ReservationChangedChangeModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses logs/ReservationCancellationFeeChangeModel`
