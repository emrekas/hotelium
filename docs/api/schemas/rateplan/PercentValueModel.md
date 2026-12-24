# rateplan/PercentValueModel
type: object | 6 ops

## Fields
- percent (integer(int32), req) [range 0..100] - Percent to take from the base. Must be between 0 and 100.
- limit (integer(int32), null) - If set, limits the calculation base to the specified number of time slices, starting from the beginning. If not set, the entire stay will be used as a base.
- includeServiceIds (array<string>, null) - Services included in the calculation base. If none are set, only charges for the unit will be used. The services are only included, if they are part of the rate plan. Extra services are ignored.

Nested in: [FeeDetailsModel](FeeDetailsModel.md)
Reaches 6 operation(s) through nesting; run `tools/spec uses rateplan/PercentValueModel`
