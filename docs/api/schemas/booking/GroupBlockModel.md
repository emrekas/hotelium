# booking/GroupBlockModel
type: object | 2 ops

## Fields
- id (string, req) - Block id
- status (string, req) enum: Tentative|Definite|Canceled|Optional - Status of the block
- property ([EmbeddedPropertyModel](EmbeddedPropertyModel.md), req)
- ratePlan ([EmbeddedRatePlanModel](EmbeddedRatePlanModel.md), req)
- unitGroup ([EmbeddedUnitGroupModel](EmbeddedUnitGroupModel.md), req)
- marketSegment ([EmbeddedMarketSegmentModel](EmbeddedMarketSegmentModel.md))
- grossDailyRate ([MonetaryValueModel](MonetaryValueModel.md), req)
- rateIncludesCityTax (boolean) - Whether the gross daily rate includes the city taxes that are configured as included in the rate. They're deducted from it for the guests of a picked up reservation. Blocks created before this was introduced don't include them, until their gross daily rate is changed
- from (string(date-time), req) - Start date and time from which the inventory will be blocked
- to (string(date-time), req) - End date and time until which the inventory will be blocked
- blockedUnits (integer(int32), req) - Number of units blocked
- pickedReservations (integer(int32), req) - Number of reservations already picked from this block
- created (string(date-time), req) - Date of creation
- modified (string(date-time), req) - Date of last modification

Nested in: [GroupItemModel](GroupItemModel.md), [GroupModel](GroupModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/GroupBlockModel`
