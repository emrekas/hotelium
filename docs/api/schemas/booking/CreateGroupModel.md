# booking/CreateGroupModel
type: object | 1 op
With this request you can create a group booking request

## Fields
- name (string, req) [len 1..] - Name of the group
- booker ([BookerModel](BookerModel.md), req)
- comment (string, null) - Additional information and comments
- bookerComment (string, null) - Additional information and comment by the booker
- paymentAccount ([CreatePaymentAccountModel](CreatePaymentAccountModel.md))
- registeredCard ([RegisteredCardModel](RegisteredCardModel.md))
- propertyIds (array<string>, req) - List of property ids the group booking belongs to

Used by (request): [BookingGroupsPost](../../ops/booking/BookingGroupsPost.md)
