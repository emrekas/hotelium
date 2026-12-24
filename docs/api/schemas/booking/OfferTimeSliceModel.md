# booking/OfferTimeSliceModel
type: object | 2 ops

## Fields
- from (string(date-time), req) - The start date and time for this time slice
- to (string(date-time), req) - The end date and time for this time slice
- availableUnits (integer(int32), req) - The number of available units for that time slice
- baseAmount ([AmountModel](AmountModel.md), req)
- totalGrossAmount ([MonetaryValueModel](MonetaryValueModel.md), req)
- includedServices (array<[OfferServiceModel](OfferServiceModel.md)>, null) - The breakdown for services included in the offer

Nested in: [OfferModel](OfferModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/OfferTimeSliceModel`
