# booking/TimeSliceOfferItemModel
type: object | 1 op

## Fields
- unitGroup ([EmbeddedUnitGroupModel](EmbeddedUnitGroupModel.md), req)
- minGuaranteeType (string, null) enum: PM6Hold|CreditCard|Prepayment|Company|Ota - The minimum guarantee type for the offer
- minAdvance ([PeriodModel](PeriodModel.md))
- maxAdvance ([PeriodModel](PeriodModel.md))
- available (integer(int32), req) - The number of available units for the offer
- availableUnits (integer(int32), req) - The number of available units for the offer considering overbookings
- restrictions ([RateRestrictionsModel](RateRestrictionsModel.md))
- prices (array<[PerOccupancyPriceItemModel](PerOccupancyPriceItemModel.md)>, null) - The prices for this offer

Nested in: [TimeSliceItemModel](TimeSliceItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses booking/TimeSliceOfferItemModel`
