# booking/OfferServiceModel
type: object | 2 ops

## Fields
- service ([EmbeddedServiceModel](EmbeddedServiceModel.md), req)
- serviceDate (string(date), req) - The date this service is delivered
- count (integer(int32), req) - The default count of offered services. For services whose pricing unit is 'Person' it will be based on the adults and children specified, otherwise 1.
- availableCount (integer(int32), null) - If set - the number of services available (only for the limited service). If not set - the service is unlimited.
- amount ([AmountModel](AmountModel.md), req)
- pricingMode (string, req) enum: Included|Additional - Whether the service price is included in or added to the base rate

Nested in: [OfferTimeSliceModel](OfferTimeSliceModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/OfferServiceModel`
