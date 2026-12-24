# rateplan/CancellationPolicyItemModel
type: object | 1 op

## Fields
- id (string, req) - Id
- name (string, req) [len 1..] - Name
- code (string, req) - The code for the cancellation policy
- description (string, req) [len 1..] - Description
- propertyId (string, req) - The id of the property where the cancellation policy was created
- periodFromReference ([PeriodModel](PeriodModel.md), req)
- reference (string, req) enum: PriorToArrival|AfterBooking - The due date for the cancellation policy will be calculated based on this reference point, and the defined time period. Examples: - 1 day and 12 hours prior to arrival - 0 prior to arrival (meaning, cancellations are always free) - 24 hours after booking - 0 after booking (meaning, cancellations ar never free)
- fee ([FeeDetailsModel](FeeDetailsModel.md), req)

Nested in: [CancellationPolicyListModel](CancellationPolicyListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/CancellationPolicyItemModel`
