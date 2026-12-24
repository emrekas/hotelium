# rateplan/AvailabilityModel
type: object | 3 ops

## Fields
- mode (string, req) enum: Arrival|Departure|Daily - You can choose if the service will only be offered for the arrival or departure time slice like early check-in or a final cleaning service. You can also define a service that is available to be booked for the whole stay. The property defaults to 'Daily'.
- quantity (integer(int32), null) - Quota/Limit for service. By default service is unlimited.
- daysOfWeek (array<string>, null) enum: Monday|Tuesday|Wednesday|Thursday|Friday|Saturday|Sunday - You can choose if the service should be available for specific days of the week

Nested in: [CreateServiceModel](CreateServiceModel.md), [ServiceItemModel](ServiceItemModel.md), [ServiceModel](ServiceModel.md)
Reaches 3 operation(s) through nesting; run `tools/spec uses rateplan/AvailabilityModel`
