# rateplan/RatePlanItemModel
type: object | 1 op

## Fields
- id (string, req) - The rate plan id
- code (string, req) - The code for the rate plan that can be shown in reports and table views
- name (string, req) [len 1..] - The name for the rate plan
- description (string, req) [len 1..] - The description for the rate plan
- minGuaranteeType (string, req) enum: PM6Hold|CreditCard|Prepayment|Company - The minimum guarantee to be provided when this rate plan is booked so the reservation will be guaranteed to the guest
- priceCalculationMode (string) enum: Truncate|Round - The calculation mode is used when calculating the adults' surcharges and derived rates. Defaults to Truncate. Example: for a rate of 125.99 and a surcharge of +10%, when Truncate is selected, the result would be 125.99 + 12 = 137.99 When Round is selected, the result would be 125.99 + 12.60 = 138.59
- property ([EmbeddedPropertyModel](EmbeddedPropertyModel.md), req)
- unitGroup ([EmbeddedUnitGroupModel](EmbeddedUnitGroupModel.md), req)
- cancellationPolicy ([EmbeddedCancellationPolicyModel](EmbeddedCancellationPolicyModel.md), req)
- noShowPolicy ([EmbeddedNoShowPolicyModel](EmbeddedNoShowPolicyModel.md), req)
- channelCodes (array<string>, req) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel codes the rate plan is sold through
- promoCodes (array<string>, null) - The rate codes for promotional and hidden rates. If at least one code is set the rate will be not publicly visible anymore and only be offered when one of the promo codes is given in the offer request. For backward compatibility it is still not possible to set multiple promo codes.
- timeSliceDefinition ([EmbeddedTimeSliceDefinitionModel](EmbeddedTimeSliceDefinitionModel.md), req)
- restrictions ([BookingRestrictionsModel](BookingRestrictionsModel.md))
- bookingPeriods (array<[BookingPeriodModel](BookingPeriodModel.md)>, null) - Time periods when the rate plan is bookable
- isBookable (boolean, req) - Indicates whether the rate plan has an active booking period
- isSubjectToCityTax (boolean, req) - Whether the rate plan is subject to city tax or not
- pricingRule ([PricingRuleModel](PricingRuleModel.md))
- isDerived (boolean, req) - Indicates whether the rates for this rate plan are derived from another rate plan
- derivationLevel (integer(int32), req) - Indicates the derivation level of the rate plan. When zero, it is a rate plan with manually managed prices.
- surcharges (array<[SurchargeModel](SurchargeModel.md)>, null) - Additional charges for more than single occupancy. The percent or absolute value will be added to the manually defined or calculated derived rates.
- ageCategories (array<[RatePlanAgeCategoryModel](RatePlanAgeCategoryModel.md)>, null) - Additional charges per age category.
- includedServices (array<[RatePlanServiceItemModel](RatePlanServiceItemModel.md)>, null) - Services that are included in the rate plan
- companies (array<[CompanyRatePlanModel](CompanyRatePlanModel.md)>, null) - Companies that can use this rate plan
- ratesRange ([RatesRangeModel](RatesRangeModel.md))
- accountingConfigs (array<[AccountingConfigModel](AccountingConfigModel.md)>, req) - The collection of accounting configs with validity periods.
- marketSegment ([EmbeddedMarketSegmentModel](EmbeddedMarketSegmentModel.md))
- isArchived (boolean, null) - Whether the rate plan is archived or not.

Nested in: [RatePlanListModel](RatePlanListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/RatePlanItemModel`
