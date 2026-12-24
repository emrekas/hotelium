# POST /booking/v1/blocks
BookingBlocksPost | service: booking | tag: Block | kind: write
Summary: Creates a block
Auth: oauth2, any of scopes: blocks.create, reservations.manage, admin | fine-grained permission: core.blocks.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateBlockModel](../../schemas/booking/CreateBlockModel.md)
- groupId (string, req) - ID of the group that reserved the block
- ratePlanId (string, req) - The rate plan
- from (string, req) - Start date and time from which the inventory will be blocked
- to (string, req) - End date and time until which the inventory will be blocked. Cannot be more than 5 years after the start date.
- grossDailyRate ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- timeSlices (array<[CreateBlockTimeSliceModel](../../schemas/booking/CreateBlockTimeSliceModel.md)>, null) - The list of blocked units for each time slice
  - blockedUnits (integer(int32), req) - Number of units blocked for the time slice
- blockedUnits (integer(int32), null) - Number of units to block for the defined time period
- promoCode (string, null) - The promo code associated with a certain special offer
- corporateCode (string, null) - The corporate code associated with a certain special offer
- marketSegmentId (string, null) - The market segment Id for this block. Must be a valid market segment ID defined at the property level. Picked-up reservations will inherit this value by default

## Responses
201 The block was created successfully. -> [BlockCreatedModel](../../schemas/booking/BlockCreatedModel.md) [headers: Location]
- id (string, req) - Block id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [BlockCreatedModel](../../schemas/booking/BlockCreatedModel.md), [CreateBlockModel](../../schemas/booking/CreateBlockModel.md) ; needs: body.groupId <- [BookingGroupsGet](BookingGroupsGet.md), [BookingGroupsPost](BookingGroupsPost.md); body.ratePlanId <- [RateplanRate-plansGet](../rateplan/RateplanRate-plansGet.md), [RateplanRate-plansPost](../rateplan/RateplanRate-plansPost.md) ; feeds: [BookingBlock-actionsByIdAmendPut](BookingBlock-actionsByIdAmendPut.md), [BookingBlock-actionsByIdCancelPut](BookingBlock-actionsByIdCancelPut.md), [BookingBlock-actionsByIdConfirmPut](BookingBlock-actionsByIdConfirmPut.md), [BookingBlock-actionsByIdCutoff-optionalPut](BookingBlock-actionsByIdCutoff-optionalPut.md), [BookingBlock-actionsByIdReleasePut](BookingBlock-actionsByIdReleasePut.md), [BookingBlock-actionsByIdSet-to-optionalPut](BookingBlock-actionsByIdSet-to-optionalPut.md), +6 more
