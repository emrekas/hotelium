# availability/ServiceAvailabilityItemModel
type: object | 1 op

## Fields
- service ([EmbeddedServiceModel](EmbeddedServiceModel.md), req)
- quantity (integer(int32), req) - The total number of services available.
- soldCount (integer(int32), req) - The number of sold services including included services picked up from blocks
- availableCount (integer(int32), req) - The number of services still available. This is the total quantity excluding the already sold services.
- serviceDate (string(date), req) - The date this service is delivered
- block ([BlockServicesModel](BlockServicesModel.md), req)

Nested in: [ServiceAvailabilityTimeSliceItemModel](ServiceAvailabilityTimeSliceItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses availability/ServiceAvailabilityItemModel`
