# booking/GroupItemModel
type: object | 1 op

## Fields
- id (string, req) - Group id
- from (string(date-time), null) - Start date and time of the earliest block for this group
- to (string(date-time), null) - End date and time of the latest block for this group
- name (string, req) [len 1..] - Name of the group
- booker ([BookerModel](BookerModel.md))
- comment (string, null) - Additional information and comments
- bookerComment (string, null) - Additional information and comment by the booker
- paymentAccount ([PaymentAccountModel](PaymentAccountModel.md))
- hasActivePaymentAccount (boolean) - True if the booking has at least one active payment account, false otherwise. This is a read-only property and is not set by the client. It is used to determine if the booking has an active payment account without having to retrieve the payment account details.
- created (string(date-time), req) - Date of creation
- modified (string(date-time), req) - Date of last modification
- blocks (array<[GroupBlockModel](GroupBlockModel.md)>, null) - Blocks within this group
- actions (array<[ActionModel[GroupAction,NotAllowedGroupActionReason]](ActionModel_GroupAction_NotAllowedGroupActionReason.md)>, null) - The list of actions for this group
- propertyIds (array<string>, req) - The list of property ids this group belongs to

Nested in: [GroupListModel](GroupListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses booking/GroupItemModel`
