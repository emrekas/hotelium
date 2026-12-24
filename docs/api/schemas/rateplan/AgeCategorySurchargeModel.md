# rateplan/AgeCategorySurchargeModel
type: object | 4 ops

## Fields
- adults (integer(int32), req) - The number of adults
- value (number(double), req) [range 0..] - The absolute value in the currency of the rate plan as surcharge for each child accompanied by the given number of 'adults'. The minimum value is 0.

Nested in: [RatePlanAgeCategoryModel](RatePlanAgeCategoryModel.md)
Reaches 4 operation(s) through nesting; run `tools/spec uses rateplan/AgeCategorySurchargeModel`
