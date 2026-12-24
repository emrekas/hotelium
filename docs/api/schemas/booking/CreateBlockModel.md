# booking/CreateBlockModel
type: object | 1 op

## Fields
- groupId (string, req) - ID of the group that reserved the block
- ratePlanId (string, req) - The rate plan
- from (string, req) - Start date and time from which the inventory will be blocked
- to (string, req) - End date and time until which the inventory will be blocked. Cannot be more than 5 years after the start date.
- grossDailyRate ([MonetaryValueModel](MonetaryValueModel.md), req)
- timeSlices (array<[CreateBlockTimeSliceModel](CreateBlockTimeSliceModel.md)>, null) - The list of blocked units for each time slice
- blockedUnits (integer(int32), null) - Number of units to block for the defined time period
- promoCode (string, null) - The promo code associated with a certain special offer
- corporateCode (string, null) - The corporate code associated with a certain special offer
- marketSegmentId (string, null) - The market segment Id for this block. Must be a valid market segment ID defined at the property level. Picked-up reservations will inherit this value by default

Example: {"from":"2026-11-22","grossDailyRate":{"amount":160,"currency":"EUR"},"groupId":"XPGMSXGF","marketSegmentId":"BUSR","ratePlanId":"MUC-NONREF-SGL","timeSlices":[{"blockedUnits":3},{"blockedUnits":0},{"blockedUnits":7}],"to":"2026-11-25"}

Used by (request): [BookingBlocksPost](../../ops/booking/BookingBlocksPost.md)
