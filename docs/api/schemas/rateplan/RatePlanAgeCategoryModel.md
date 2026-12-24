# rateplan/RatePlanAgeCategoryModel
type: object | 4 ops

## Fields
- id (string, req) - The id of the age category
- surcharges (array<[AgeCategorySurchargeModel](AgeCategorySurchargeModel.md)>, req) - Additional charges for the current age category. The absolute value will be added to the manually defined or calculated derived rates. The values for 'adults' must be unique within the list, and starting from 1. Values equal or higher than the maximum unit group occupancy will be silently ignored.

Nested in: [CreateRatePlanModel](CreateRatePlanModel.md), [RatePlanItemModel](RatePlanItemModel.md), [RatePlanModel](RatePlanModel.md), [ReplaceRatePlanModel](ReplaceRatePlanModel.md)
Reaches 4 operation(s) through nesting; run `tools/spec uses rateplan/RatePlanAgeCategoryModel`
