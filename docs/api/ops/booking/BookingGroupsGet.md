# GET /booking/v1/groups
BookingGroupsGet | service: booking | tag: Group | kind: read
Summary: Returns a list of all group bookings, filtered by the specified parameters.
Returns a list of all group bookings, filtered by the specified parameters.
If no parameters are set, returns the entire list
Auth: oauth2, any of scopes: groups.read, reservations.read, reservations.manage, admin | fine-grained permission: core.groups.read

## Parameters
- textSearch (query, string, opt) - This will filter all group bookings for the provided free text. Currently it only looks up if either the group name, lastname, firstname, email or company name of the booker contains one of the provided values
- propertyIds (query, array<string>, opt) - Filter result by requested properties
- from (query, string(date-time), opt) - The start of the time range. All groups that have blocks overlapping with the interval specified by from and to will be returned
- to (query, string(date-time), opt) - The end of the time range. All groups that have blocks overlapping with the interval specified by from and to will be returned
- hasActivePaymentAccount (query, boolean, opt) - If set to `true`, returns only the groups with an active payment account. If set to `false`, returns only the groups without an active payment account.
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- expand (query, array<string>, opt) enum: blocks|actions - List of all embedded resources that should be expanded in the response. Possible values are: blocks, actions. All other values will be silently ignored.

## Responses
200 -> [GroupListModel](../../schemas/booking/GroupListModel.md)
- groups (array<[GroupItemModel](../../schemas/booking/GroupItemModel.md)>, req)
  - id (string, req) - Group id
  - from (string(date-time), null) - Start date and time of the earliest block for this group
  - to (string(date-time), null) - End date and time of the latest block for this group
  - name (string, req) [len 1..] - Name of the group
  - booker ([BookerModel](../../schemas/booking/BookerModel.md))
  - comment (string, null) - Additional information and comments
  - bookerComment (string, null) - Additional information and comment by the booker
  - paymentAccount ([PaymentAccountModel](../../schemas/booking/PaymentAccountModel.md))
  - hasActivePaymentAccount (boolean) - True if the booking has at least one active payment account, false otherwise. This is a read-only property and is not set by the client. It is used to determine if the booking has an active payment account without having to retrieve the payment account details.
  - created (string(date-time), req) - Date of creation
  - modified (string(date-time), req) - Date of last modification
  - blocks (array<[GroupBlockModel](../../schemas/booking/GroupBlockModel.md)>, null) - Blocks within this group
  - actions (array<[ActionModel[GroupAction,NotAllowedGroupActionReason]](../../schemas/booking/ActionModel_GroupAction_NotAllowedGroupActionReason.md)>, null) - The list of actions for this group
  - propertyIds (array<string>, req) - The list of property ids this group belongs to
- count (integer(int64), req) - Total count of items
204 No group bookings found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [GroupListModel](../../schemas/booking/GroupListModel.md) ; feeds: [BookingBlocksPost](BookingBlocksPost.md), [BookingGroupsByIdDelete](BookingGroupsByIdDelete.md), [BookingGroupsByIdGet](BookingGroupsByIdGet.md), [BookingGroupsByIdHead](BookingGroupsByIdHead.md), [BookingGroupsByIdPatch](BookingGroupsByIdPatch.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), +2 more
