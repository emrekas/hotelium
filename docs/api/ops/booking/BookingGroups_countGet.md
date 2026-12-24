# GET /booking/v1/groups/$count
BookingGroups$countGet | service: booking | tag: Group | kind: read
Summary: Returns number of group bookings
Returns number of group bookings matching the filter criteria
Auth: oauth2, any of scopes: groups.read, reservations.read, reservations.manage, admin | fine-grained permission: core.groups.read

## Parameters
- textSearch (query, string, opt) - This will filter all group bookings for the provided free text. Currently it only looks up if either the group name, lastname, firstname, email or company name of the booker contains one of the provided values
- propertyIds (query, array<string>, opt) - Filter result by requested properties
- from (query, string(date-time), opt) - The start of the time range. All groups that have blocks overlapping with the interval specified by from and to will be returned
- to (query, string(date-time), opt) - The end of the time range. All groups that have blocks overlapping with the interval specified by from and to will be returned
- hasActivePaymentAccount (query, boolean, opt) - If set to `true`, returns only the groups with an active payment account. If set to `false`, returns only the groups without an active payment account.

## Responses
200 Success -> [CountModel](../../schemas/booking/CountModel.md)
- count (integer(int64), req)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CountModel](../../schemas/booking/CountModel.md) ; also used by: CountModel: [BookingBlocks$countGet](BookingBlocks_countGet.md), [BookingReservations$countGet](BookingReservations_countGet.md)
