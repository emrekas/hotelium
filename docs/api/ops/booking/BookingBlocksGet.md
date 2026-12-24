# GET /booking/v1/blocks
BookingBlocksGet | service: booking | tag: Block | kind: read
Summary: Returns a list of blocks
Returns a list of all blocks, filtered by the specified parameters. If no parameters are set, returns the entire list.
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
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- expand (query, array<string>, opt) enum: actions|timeSlices - List of all embedded resources that should be expanded in the response. Possible values are: actions, timeSlices. All other values will be silently ignored.

## Responses
200 -> [BlockListModel](../../schemas/booking/BlockListModel.md)
- blocks (array<[BlockItemModel](../../schemas/booking/BlockItemModel.md)>, req) - List of blocks
  - id (string, req) - Block id
  - group ([EmbeddedGroupModel](../../schemas/booking/EmbeddedGroupModel.md), req)
  - status (string, req) enum: Tentative|Definite|Canceled|Optional - Status of the block
  - property ([EmbeddedPropertyModel](../../schemas/booking/EmbeddedPropertyModel.md), req)
  - ratePlan ([EmbeddedRatePlanModel](../../schemas/booking/EmbeddedRatePlanModel.md), req)
  - unitGroup ([EmbeddedUnitGroupModel](../../schemas/booking/EmbeddedUnitGroupModel.md), req)
  - grossDailyRate ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - rateIncludesCityTax (boolean) - Whether the gross daily rate includes the city taxes that are configured as included in the rate. They're deducted from it for the guests of a picked up reservation. Blocks created before this was introduced don't include them, until their gross daily rate is changed
  - from (string(date-time), req) - Start date and time from which the inventory will be blocked
  - to (string(date-time), req) - End date and time until which the inventory will be blocked
  - pickedReservations (integer(int32), req) - Number of reservations already picked from this block
  - marketSegment ([EmbeddedMarketSegmentModel](../../schemas/booking/EmbeddedMarketSegmentModel.md))
  - promoCode (string, null) - The promo code associated with a certain special offer used to create the block
  - corporateCode (string, null) - The corporate code associated with a certain special offer used to create the block
  - created (string(date-time), req) - Date of creation
  - modified (string(date-time), req) - Date of last modification
  - timeSlices (array<[BlockTimeSliceModel](../../schemas/booking/BlockTimeSliceModel.md)>, null) - The list of blocked units for each time slice
  - actions (array<[ActionModel[BlockAction,NotAllowedBlockActionReason]](../../schemas/booking/ActionModel_BlockAction_NotAllowedBlockActionReason.md)>, null) - The list of actions for this block
  - optionalCutoff (string(date-time), null) - Optional cutoff date, populated only when the block is in status Optional
  - optionalCutoffBehavior (string, null) enum: DoNothing|AutoRelease - Optional cutoff behavior, populated only when the block is in status Optional
  - isOptionalDeductingInventory (boolean, null) - Whether this optional block reduces availability, populated only when the block is in status Optional
- count (integer(int64), req) - Total count of items
204 No blocks found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [BlockListModel](../../schemas/booking/BlockListModel.md) ; feeds: [BookingBlock-actionsByIdAmendPut](BookingBlock-actionsByIdAmendPut.md), [BookingBlock-actionsByIdCancelPut](BookingBlock-actionsByIdCancelPut.md), [BookingBlock-actionsByIdConfirmPut](BookingBlock-actionsByIdConfirmPut.md), [BookingBlock-actionsByIdCutoff-optionalPut](BookingBlock-actionsByIdCutoff-optionalPut.md), [BookingBlock-actionsByIdReleasePut](BookingBlock-actionsByIdReleasePut.md), [BookingBlock-actionsByIdSet-to-optionalPut](BookingBlock-actionsByIdSet-to-optionalPut.md), +6 more
