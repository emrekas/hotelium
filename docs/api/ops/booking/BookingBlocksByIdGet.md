# GET /booking/v1/blocks/{id}
BookingBlocksByIdGet | service: booking | tag: Block | kind: read
Summary: Returns a specific block.
Retrieves a block, specified by its ID.
Auth: oauth2, any of scopes: blocks.read, reservations.read, reservations.manage, admin | fine-grained permission: core.blocks.read

## Parameters
- id (path, string, req) - Id of the block to be retrieved.
- expand (query, array<string>, opt) enum: actions|timeSlices - List of all embedded resources that should be expanded in the response. Possible values are: actions, timeSlices. All other values will be silently ignored.

## Responses
200 Success -> [BlockModel](../../schemas/booking/BlockModel.md)
- id (string, req) - Block id
- group ([EmbeddedGroupModel](../../schemas/booking/EmbeddedGroupModel.md), req)
  - id (string, req) - Group booking id
  - name (string, null) - Name of the group
- status (string, req) enum: Tentative|Definite|Canceled|Optional - Status of the block. Tentative will just mark inventory as requested, but still allows to sell it through other channels. Definite will block the inventory for selling through other channels
- property ([EmbeddedPropertyModel](../../schemas/booking/EmbeddedPropertyModel.md), req)
  - id (string, req) - The property id
  - code (string, null) - The code for the property that can be shown in reports and table views
  - name (string, null) - The name for the property
  - description (string, ro, null) - The description for the property
- ratePlan ([EmbeddedRatePlanModel](../../schemas/booking/EmbeddedRatePlanModel.md), req)
  - id (string, req) - The rate plan id
  - code (string, null) - The code for the rate plan that can be shown in reports and table views
  - name (string, null) - The name for the rate plan
  - description (string, null) - The description for the rate plan
  - isSubjectToCityTax (boolean, req) - Whether the rate plan is subject to city tax or not
- unitGroup ([EmbeddedUnitGroupModel](../../schemas/booking/EmbeddedUnitGroupModel.md), req)
  - id (string, req) - The unit group id
  - code (string, null) - The code for the unit group that can be shown in reports and table views
  - name (string, null) - The name for the unit group
  - description (string, null) - The description for the unit group
  - type (string, null) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - The unit group type
- grossDailyRate ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- rateIncludesCityTax (boolean) - Whether the gross daily rate includes the city taxes that are configured as included in the rate. They're deducted from it for the guests of a picked up reservation. Blocks created before this was introduced don't include them, until their gross daily rate is changed
- from (string(date-time), req) - Start date and time from which the inventory will be blocked
- to (string(date-time), req) - End date and time until which the inventory will be blocked
- pickedReservations (integer(int32), req) - Number of reservations already picked from this block
- marketSegment ([EmbeddedMarketSegmentModel](../../schemas/booking/EmbeddedMarketSegmentModel.md))
  - id (string, req) - The market segment id
  - code (string, null) - The market segment code
  - name (string, null) - The market segment name
- promoCode (string, null) - The promo code associated with a certain special offer used to create the block
- corporateCode (string, null) - The corporate code associated with a certain special offer used to create the block
- created (string(date-time), req) - Date of creation
- modified (string(date-time), req) - Date of last modification
- timeSlices (array<[BlockTimeSliceModel](../../schemas/booking/BlockTimeSliceModel.md)>, null) - The list of time slices for this block
  - from (string(date-time), req) - Start date and time from which units will be blocked
  - to (string(date-time), req) - End date and time until which units will be blocked
  - blockedUnits (integer(int32), req) - Number of units blocked for this time slice
  - pickedUnits (integer(int32), req) - Number of units which have picked reservations for this time slice
  - baseAmount ([AmountModel](../../schemas/booking/AmountModel.md), req)
  - totalGrossAmount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
- actions (array<[ActionModel[BlockAction,NotAllowedBlockActionReason]](../../schemas/booking/ActionModel_BlockAction_NotAllowedBlockActionReason.md)>, null) - The list of actions for this block
  - action (string, req) enum: Delete|Confirm|Release|Cancel|Pickup|Modify|Wash|SetToOptional
  - isAllowed (boolean, req)
  - reasons (array<[ActionReasonModel[NotAllowedBlockActionReason]](../../schemas/booking/ActionReasonModel_NotAllowedBlockActionReason.md)>, null)
- optionalCutoff (string(date-time), null) - Optional cutoff date, populated only when the block is in status Optional
- optionalCutoffBehavior (string, null) enum: DoNothing|AutoRelease - Optional cutoff behavior, populated only when the block is in status Optional
- isOptionalDeductingInventory (boolean, null) - Whether this optional block reduces availability, populated only when the block is in status Optional

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [BlockModel](../../schemas/booking/BlockModel.md) ; needs: id <- [BookingBlocksGet](BookingBlocksGet.md), [BookingBlocksPost](BookingBlocksPost.md)
