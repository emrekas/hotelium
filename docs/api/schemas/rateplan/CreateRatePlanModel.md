# rateplan/CreateRatePlanModel
type: object | 1 op

## Fields
- code (string, req) [len 3..20, pattern ^[a-zA-Z0-9_]*$] - The code for the rate plan that can be shown in reports and table views
- propertyId (string, req) - The id of the property for which the rate plan will be created
- unitGroupId (string, req) - The id of the unit group offered with this rate plan
- cancellationPolicyId (string, req) - The id of the cancellation policy valid for this rate plan
- noShowPolicyId (string, null) - The id of the no-show policy valid for this rate plan
- channelCodes (array<string>, req) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel codes the rate plan is sold through
- promoCodes (array<string>, null) - The rate codes for promotional and hidden rates. If at least one code is set the rate will be not publicly visible anymore and only be offered when one of the promo codes is given in the offer request. For backward compatibility it is still not possible to set multiple promo codes.
- isSubjectToCityTax (boolean, null) - Whether the rate plan is subject to city tax or not. Default value is `true`
- timeSliceDefinitionId (string, req) - Defines the time periods for which the unit group related to this rate plan is rented out
- name (map<string,string>, req) - The name for the rate plan
- description (map<string,string>, req) - The description for the rate plan
- minGuaranteeType (string, req) enum: PM6Hold|CreditCard|Prepayment|Company - The minimum guarantee to be provided when this rate plan is booked so the reservation will be guaranteed to the guest
- priceCalculationMode (string, null) enum: Truncate|Round - The calculation mode is used when calculating the adults' surcharges and derived rates. Defaults to Truncate. Example: for a rate of 125.99 and a surcharge of +10%, when Truncate is selected, the result would be 125.99 + 12 = 137.99 When Round is selected, the result would be 125.99 + 12.60 = 138.59
- bookingPeriods (array<[BookingPeriodModel](BookingPeriodModel.md)>, null) - Time periods when the rate plan is bookable
- restrictions ([BookingRestrictionsModel](BookingRestrictionsModel.md))
- pricingRule ([CreatePricingRuleModel](CreatePricingRuleModel.md))
- surcharges (array<[SurchargeModel](SurchargeModel.md)>, null) - Additional charges for more than single occupancy. The percent or absolute value will be added to the manually defined or calculated derived rates. The values for 'adults' must be unique within the list and starting from occupancy of 2 adults. Values higher than the maximum unit group occupancy will be silently ignored. The surcharges are required for all possible occupancies defined by the 'MaxPersons' of the unit group.
- ageCategories (array<[RatePlanAgeCategoryModel](RatePlanAgeCategoryModel.md)>, null) - Additional charges per age category.
- includedServices (array<[RatePlanServiceModel](RatePlanServiceModel.md)>, null) - Services that are included in the rate plan
- companies (array<[CreateCompanyRatePlanModel](CreateCompanyRatePlanModel.md)>, null) - Companies that can use this rate plan
- accountingConfigs (array<[AccountingConfigModel](AccountingConfigModel.md)>, null) - The collection of accounting configs with validity periods. This is a temporary field, avoid using it.
- marketSegmentId (string, null) - The id of the market segment for this rate plan

Used by (request): [RateplanRate-plansPost](../../ops/rateplan/RateplanRate-plansPost.md)
