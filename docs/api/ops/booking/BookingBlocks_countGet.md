# GET /booking/v1/blocks/$count
BookingBlocks$countGet | service: booking | tag: Block | kind: read
Summary: Returns number of blocks
Returns number of blocks matching the filter criteria
Auth: oauth2, any of scopes: blocks.read, reservations.read, reservations.manage, admin | fine-grained permission: core.blocks.read

## Parameters
- groupId (query, string, opt) - Return blocks for the specific group
- propertyIds (query, array<string>, opt) - Return blocks filtered by properties
- status (query, array<string>, opt) enum: Tentative|Definite|Canceled|Optional - Return blocks filtered by statuses
- unitGroupIds (query, array<string>, opt) - Return blocks with any of the specified unit groups
- ratePlanIds (query, array<string>, opt) - Return blocks with any of the specified rate plans
- timeSliceDefinitionIds (query, array<string>, opt) - Return blocks with any of the specified time slice definitions
- unitGroupTypes (query, array<string>, opt) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - Return blocks with any of the specified unit group types
- timeSliceTemplate (query, string, opt) enum: DayUse|OverNight - The time slice template, defaults to 'over night'
- from (query, string(date-time), opt) - The start of the time range. All blocks that are overlapping with the interval specified by from and to will be returned
- to (query, string(date-time), opt) - The end of the time range. All blocks that are overlapping with the interval specified by from and to will be returned

## Responses
200 Success -> [CountModel](../../schemas/booking/CountModel.md)
- count (integer(int64), req)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CountModel](../../schemas/booking/CountModel.md) ; also used by: CountModel: [BookingGroups$countGet](BookingGroups_countGet.md), [BookingReservations$countGet](BookingReservations_countGet.md)
