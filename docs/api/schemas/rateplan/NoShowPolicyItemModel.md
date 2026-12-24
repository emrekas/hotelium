# rateplan/NoShowPolicyItemModel
type: object | 1 op

## Fields
- id (string, req) - The no-show policy id
- code (string, req) - The code for the policy
- name (string, req) [len 1..] - The name for the no-show policy
- description (string, req) [len 1..] - The description for the no-show policy
- propertyId (string, req) - The id of the property where the no-show policy was created
- fee ([FeeDetailsModel](FeeDetailsModel.md), req)

Nested in: [NoShowPolicyListModel](NoShowPolicyListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/NoShowPolicyItemModel`
