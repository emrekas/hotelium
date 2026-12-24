# GET /rateplan/v1/rate-plans
RateplanRate-plansGet | service: rateplan | tag: RatePlan | kind: read
Summary: Get a rate plan list
Get the list of rate plans depending on client scopes.
If a client has no additional scopes, only public rate plans are returned.
The 'rateplans.read-corporate' scope adds corporate rate plans to the response.
Auth: oauth2, any of scopes: rateplans.read, setup.read, setup.manage, admin | fine-grained permission: core.rate_plans.read

## Parameters
- propertyId (query, string, opt) - Return rate plans for the specific property
- ratePlanCodes (query, array<string>, opt) - Return rate plans filtered by requested codes
- includedServiceIds (query, array<string>, opt) - Return rate plans that have any of the requested included services
- channelCodes (query, array<string>, opt) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - Return rate plans that are sold though any of the specified channels
- promoCodes (query, array<string>, opt) - Return rate plans that have any of the requested promo codes
- companyIds (query, array<string>, opt) - Return rate plans filtered by requested companies
- baseRatePlanIds (query, array<string>, opt) - Return rate plans derived from any of the specified rate plans
- unitGroupIds (query, array<string>, opt) - Return rate plans with any of the specified unit groups
- timeSliceDefinitionIds (query, array<string>, opt) - Return rate plans with any of the specified time slice definitions
- unitGroupTypes (query, array<string>, opt) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - Return rate plans with any of the specified unit group types
- timeSliceTemplate (query, string, opt) enum: DayUse|OverNight - The time slice template, defaults to 'over night'
- minGuaranteeTypes (query, array<string>, opt) enum: PM6Hold|CreditCard|Prepayment|Company - Return rate plans with any of the specified min guarantee types
- cancellationPolicyIds (query, array<string>, opt) - Return rate plans with any of the specified cancellation policies
- noShowPolicyIds (query, array<string>, opt) - Return rate plans with any of the specified no-show policies
- isDerived (query, boolean, opt) - Return only derived or base rate plans
- derivationLevelFilter (query, array<string>, opt) - This will filter rate plans based on their derivation level. You can provide an array of string expressions which all need to apply. Each expression has the form of 'OPERATION_VALUE' where VALUE needs to be of the valid format of the property type and OPERATION can be: 'eq' for equals 'neq' for not equals 'lt' for less than 'gt' for greater than 'lte' for less than or equals 'gte' for greater than or equals For instance 'eq_5' would mean the value should equal 5 'lte_7' would mean the value should be less than or equal to 7
- includeArchived (query, boolean, opt) - Return archived rate plans. Defaults to false
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- expand (query, array<string>, opt) enum: property|unitGroup|cancellationPolicy|services|bookingPeriods|surcharges|ageCategories - List of all embedded resources that should be expanded in the response. Possible values are: property, unitGroup, cancellationPolicy, services, bookingPeriods, surcharges, ageCategories. All other values will be silently ignored.

## Responses
200 Return all rate plans available within the client scopes. -> [RatePlanListModel](../../schemas/rateplan/RatePlanListModel.md)
- ratePlans (array<[RatePlanItemModel](../../schemas/rateplan/RatePlanItemModel.md)>, req) - List of rate plans
  - id (string, req) - The rate plan id
  - code (string, req) - The code for the rate plan that can be shown in reports and table views
  - name (string, req) [len 1..] - The name for the rate plan
  - description (string, req) [len 1..] - The description for the rate plan
  - minGuaranteeType (string, req) enum: PM6Hold|CreditCard|Prepayment|Company - The minimum guarantee to be provided when this rate plan is booked so the reservation will be guaranteed to the guest
  - priceCalculationMode (string) enum: Truncate|Round - The calculation mode is used when calculating the adults' surcharges and derived rates. Defaults to Truncate. Example: for a rate of 125.99 and a surcharge of +10%, when Truncate is selected, the result would be 125.99 + 12 = 137.99 When Round is selected, the result would be 125.99 + 12.60 = 138.59
  - property ([EmbeddedPropertyModel](../../schemas/rateplan/EmbeddedPropertyModel.md), req)
  - unitGroup ([EmbeddedUnitGroupModel](../../schemas/rateplan/EmbeddedUnitGroupModel.md), req)
  - cancellationPolicy ([EmbeddedCancellationPolicyModel](../../schemas/rateplan/EmbeddedCancellationPolicyModel.md), req)
  - noShowPolicy ([EmbeddedNoShowPolicyModel](../../schemas/rateplan/EmbeddedNoShowPolicyModel.md), req)
  - channelCodes (array<string>, req) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel codes the rate plan is sold through
  - promoCodes (array<string>, null) - The rate codes for promotional and hidden rates. If at least one code is set the rate will be not publicly visible anymore and only be offered when one of the promo codes is given in the offer request. For backward compatibility it is still not possible to set multiple promo codes.
  - timeSliceDefinition ([EmbeddedTimeSliceDefinitionModel](../../schemas/rateplan/EmbeddedTimeSliceDefinitionModel.md), req)
  - restrictions ([BookingRestrictionsModel](../../schemas/rateplan/BookingRestrictionsModel.md))
  - bookingPeriods (array<[BookingPeriodModel](../../schemas/rateplan/BookingPeriodModel.md)>, null) - Time periods when the rate plan is bookable
  - isBookable (boolean, req) - Indicates whether the rate plan has an active booking period
  - isSubjectToCityTax (boolean, req) - Whether the rate plan is subject to city tax or not
  - pricingRule ([PricingRuleModel](../../schemas/rateplan/PricingRuleModel.md))
  - isDerived (boolean, req) - Indicates whether the rates for this rate plan are derived from another rate plan
  - derivationLevel (integer(int32), req) - Indicates the derivation level of the rate plan. When zero, it is a rate plan with manually managed prices.
  - surcharges (array<[SurchargeModel](../../schemas/rateplan/SurchargeModel.md)>, null) - Additional charges for more than single occupancy. The percent or absolute value will be added to the manually defined or calculated derived rates.
  - ageCategories (array<[RatePlanAgeCategoryModel](../../schemas/rateplan/RatePlanAgeCategoryModel.md)>, null) - Additional charges per age category.
  - includedServices (array<[RatePlanServiceItemModel](../../schemas/rateplan/RatePlanServiceItemModel.md)>, null) - Services that are included in the rate plan
  - companies (array<[CompanyRatePlanModel](../../schemas/rateplan/CompanyRatePlanModel.md)>, null) - Companies that can use this rate plan
  - ratesRange ([RatesRangeModel](../../schemas/rateplan/RatesRangeModel.md))
  - accountingConfigs (array<[AccountingConfigModel](../../schemas/rateplan/AccountingConfigModel.md)>, req) - The collection of accounting configs with validity periods.
  - marketSegment ([EmbeddedMarketSegmentModel](../../schemas/rateplan/EmbeddedMarketSegmentModel.md))
  - isArchived (boolean, null) - Whether the rate plan is archived or not.
- count (integer(int64), req) - Total count of items
204 There are no rate plans found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [RatePlanListModel](../../schemas/rateplan/RatePlanListModel.md) ; feeds: [BookingBlocksPost](../booking/BookingBlocksPost.md), [BookingOffer-indexGet](../booking/BookingOffer-indexGet.md), [BookingRate-plan-offersGet](../booking/BookingRate-plan-offersGet.md), [BookingService-offersGet](../booking/BookingService-offersGet.md), [RateplanRate-plan-actionsByIdArchivePut](RateplanRate-plan-actionsByIdArchivePut.md), [RateplanRate-plansByIdDelete](RateplanRate-plansByIdDelete.md), +15 more
