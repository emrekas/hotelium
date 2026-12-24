# booking/BlockModel
type: object | 1 op

## Fields
- id (string, req) - Block id
- group ([EmbeddedGroupModel](EmbeddedGroupModel.md), req)
- status (string, req) enum: Tentative|Definite|Canceled|Optional - Status of the block. Tentative will just mark inventory as requested, but still allows to sell it through other channels. Definite will block the inventory for selling through other channels
- property ([EmbeddedPropertyModel](EmbeddedPropertyModel.md), req)
- ratePlan ([EmbeddedRatePlanModel](EmbeddedRatePlanModel.md), req)
- unitGroup ([EmbeddedUnitGroupModel](EmbeddedUnitGroupModel.md), req)
- grossDailyRate ([MonetaryValueModel](MonetaryValueModel.md), req)
- rateIncludesCityTax (boolean) - Whether the gross daily rate includes the city taxes that are configured as included in the rate. They're deducted from it for the guests of a picked up reservation. Blocks created before this was introduced don't include them, until their gross daily rate is changed
- from (string(date-time), req) - Start date and time from which the inventory will be blocked
- to (string(date-time), req) - End date and time until which the inventory will be blocked
- pickedReservations (integer(int32), req) - Number of reservations already picked from this block
- marketSegment ([EmbeddedMarketSegmentModel](EmbeddedMarketSegmentModel.md))
- promoCode (string, null) - The promo code associated with a certain special offer used to create the block
- corporateCode (string, null) - The corporate code associated with a certain special offer used to create the block
- created (string(date-time), req) - Date of creation
- modified (string(date-time), req) - Date of last modification
- timeSlices (array<[BlockTimeSliceModel](BlockTimeSliceModel.md)>, null) - The list of time slices for this block
- actions (array<[ActionModel[BlockAction,NotAllowedBlockActionReason]](ActionModel_BlockAction_NotAllowedBlockActionReason.md)>, null) - The list of actions for this block
- optionalCutoff (string(date-time), null) - Optional cutoff date, populated only when the block is in status Optional
- optionalCutoffBehavior (string, null) enum: DoNothing|AutoRelease - Optional cutoff behavior, populated only when the block is in status Optional
- isOptionalDeductingInventory (boolean, null) - Whether this optional block reduces availability, populated only when the block is in status Optional

Used by (response): [BookingBlocksByIdGet](../../ops/booking/BookingBlocksByIdGet.md)
