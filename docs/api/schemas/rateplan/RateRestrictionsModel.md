# rateplan/RateRestrictionsModel
type: object | 2 ops

## Fields
- minLengthOfStay (integer(int32), null) [range 1..] - The minimum length of stay in order to book the rate. If at least this number of time slices are covered by the stay duration the rate will be offered.
- maxLengthOfStay (integer(int32), null) [range 1..] - The maximum length of stay in order to book the rate. If not more than this number of time slices are covered by the stay duration the rate will be offered.
- closed (boolean, req) - Whether the rate can be booked for a stay-through reservation
- closedOnArrival (boolean, req) - Whether the rate can be booked on the reservation's arrival date
- closedOnDeparture (boolean, req) - Whether the rate can be booked on the reservation's departure date

Nested in: [RateItemModel](RateItemModel.md), [ReplaceRateModel](ReplaceRateModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses rateplan/RateRestrictionsModel`
