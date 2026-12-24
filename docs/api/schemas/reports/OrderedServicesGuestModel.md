# reports/OrderedServicesGuestModel
type: object | 1 op

## Fields
- title (string, null) enum: Mr|Ms|Dr|Prof|Mrs|Other - Title of the guest
- gender (string, null) enum: Female|Male|Other|Unknown - Gender of the guest
- firstName (string, null) - First name of the guest
- middleInitial (string, null) - Middle initial of the guest
- lastName (string, req) [len 1..] - Last name of the guest

Nested in: [OrderedServicesItemModel](OrderedServicesItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses reports/OrderedServicesGuestModel`
