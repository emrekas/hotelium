# POST /rateplan/v1/rate-plans
RateplanRate-plansPost | service: rateplan | tag: RatePlan | kind: write
Summary: Create a rate plan
Use this call to create a new rate plan. The rate plan will already contain empty rates, fill them later using PUT rates.
Auth: oauth2, any of scopes: rateplans.create, setup.manage, admin | fine-grained permission: core.rate_plans.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateRatePlanModel](../../schemas/rateplan/CreateRatePlanModel.md)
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
- bookingPeriods (array<[BookingPeriodModel](../../schemas/rateplan/BookingPeriodModel.md)>, null) - Time periods when the rate plan is bookable
  - from (string(date-time), req) - Start of booking period
  - to (string(date-time), req) - End of booking period
- restrictions ([BookingRestrictionsModel](../../schemas/rateplan/BookingRestrictionsModel.md))
  - minAdvance ([PeriodModel](../../schemas/rateplan/PeriodModel.md))
  - maxAdvance ([PeriodModel](../../schemas/rateplan/PeriodModel.md))
  - lateBookingUntil (string, null) - Time of day until the late booking can be made for this rate plan Restrictions: - the time has to be between the check-in (excl.) and check-out time (excl.) - can only be set, if MinAdvance is not set
- pricingRule ([CreatePricingRuleModel](../../schemas/rateplan/CreatePricingRuleModel.md))
  - baseRatePlanId (string, req) - The id of the rate plan that will be used as base when calculating the rates. The derivation level of the rate plan used as base rate plan cannot be greater than 2
  - type (string, req) enum: Absolute|Percent - The type used to control the calculation of the difference to the rates of the defined base rate plan
  - value (number(double), req) - The value used to control the calculation of the difference to the rates of the defined base rate plan. It can be a positive and a negative value. The system will prevent you to define a value that would lead to negative rates
- surcharges (array<[SurchargeModel](../../schemas/rateplan/SurchargeModel.md)>, null) - Additional charges for more than single occupancy. The percent or absolute value will be added to the manually defined or calculated derived rates. The values for 'adults' must be unique within the list and starting from occupancy of 2 adults. Values higher than the maximum unit group occupancy will be silently ignored. The surcharges are required for all possible occupancies defined by the 'MaxPersons' of the unit group.
  - adults (integer(int32), req) - The total numbers of adults
  - type (string, req) enum: Absolute|Percent - Specifies how to interpret 'Value'
  - value (number(double), req) - The percent or absolute value (in the rate plan's currency) of the surcharge
- ageCategories (array<[RatePlanAgeCategoryModel](../../schemas/rateplan/RatePlanAgeCategoryModel.md)>, null) - Additional charges per age category.
  - id (string, req) - The id of the age category
  - surcharges (array<[AgeCategorySurchargeModel](../../schemas/rateplan/AgeCategorySurchargeModel.md)>, req) - Additional charges for the current age category. The absolute value will be added to the manually defined or calculated derived rates. The values for 'adults' must be unique within the list, and starting from 1. Values equal or higher than the maximum unit group occupancy will be silently ignored.
- includedServices (array<[RatePlanServiceModel](../../schemas/rateplan/RatePlanServiceModel.md)>, null) - Services that are included in the rate plan
  - serviceId (string, req) - Service id to be included in the rate plan
  - grossPrice ([MonetaryValueModel](../../schemas/rateplan/MonetaryValueModel.md), req)
  - pricingMode (string, null) enum: Included|Additional - Whether the service price is included in or added to the base rate. The property defaults to `Included`.
- companies (array<[CreateCompanyRatePlanModel](../../schemas/rateplan/CreateCompanyRatePlanModel.md)>, null) - Companies that can use this rate plan
  - id (string, req) - Company ID that can use this rate plan
  - corporateCode (string, null) - Optional rate plan code that is used by the company. Default is companyCode-ratePlanCode. Same code can be specified for several rate plans in one company. No two companies can have a rate plan with the same code.
- accountingConfigs (array<[AccountingConfigModel](../../schemas/rateplan/AccountingConfigModel.md)>, null) - The collection of accounting configs with validity periods. This is a temporary field, avoid using it.
  - vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The VAT type
  - serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages - The service type
  - subAccountId (string, null) - The sub-accounts id
  - validFrom (string(date), req) - Which date this configuration is valid from
- marketSegmentId (string, null) - The id of the market segment for this rate plan

## Responses
201 Creation of the new rate plan was successful. -> [RatePlanCreatedModel](../../schemas/rateplan/RatePlanCreatedModel.md) [headers: Location]
- id (string, req) - The rate plan id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateRatePlanModel](../../schemas/rateplan/CreateRatePlanModel.md), [RatePlanCreatedModel](../../schemas/rateplan/RatePlanCreatedModel.md) ; needs: body.cancellationPolicyId <- [RateplanCancellation-policiesGet](RateplanCancellation-policiesGet.md), [RateplanCancellation-policiesPost](RateplanCancellation-policiesPost.md); body.propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md); body.timeSliceDefinitionId <- [SettingsPropertiesByPropertyIdTime-slice-definitionsGet](../settings/SettingsPropertiesByPropertyIdTime-slice-definitionsGet.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsPost](../settings/SettingsPropertiesByPropertyIdTime-slice-definitionsPost.md); body.unitGroupId <- [InventoryUnit-groupsGet](../inventory/InventoryUnit-groupsGet.md), [InventoryUnit-groupsPost](../inventory/InventoryUnit-groupsPost.md) ; feeds: [BookingBlocksPost](../booking/BookingBlocksPost.md), [BookingOffer-indexGet](../booking/BookingOffer-indexGet.md), [BookingRate-plan-offersGet](../booking/BookingRate-plan-offersGet.md), [BookingService-offersGet](../booking/BookingService-offersGet.md), [RateplanRate-plan-actionsByIdArchivePut](RateplanRate-plan-actionsByIdArchivePut.md), [RateplanRate-plansByIdDelete](RateplanRate-plansByIdDelete.md), +11 more
