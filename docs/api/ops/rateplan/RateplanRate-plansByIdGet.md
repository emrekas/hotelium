# GET /rateplan/v1/rate-plans/{id}
RateplanRate-plansByIdGet | service: rateplan | tag: RatePlan | kind: read
Summary: Get a rate plan
Get a rate plan by id.
To be able to read a corporate rate plan a client must additionaly have
'rateplans.read-corporate' scope assigned.
Auth: oauth2, any of scopes: rateplans.read, setup.read, setup.manage, admin | fine-grained permission: core.rate_plans.read

## Parameters
- id (path, string, req) - The id of the rate plan.
- languages (query, array<string>, opt) - 'all' or comma separated list of two-letter language codes (ISO Alpha-2)
- expand (query, array<string>, opt) enum: property|cancellationPolicy - List of all embedded resources that should be expanded in the response. Possible values are: property, cancellationPolicy. All other values will be silently ignored.

## Responses
200 Return all the rate plan data. -> [RatePlanModel](../../schemas/rateplan/RatePlanModel.md)
- id (string, req) - The rate plan id
- code (string, req) - The code for the rate plan that can be shown in reports and table views
- name (map<string,string>, req) - The name for the rate plan
- description (map<string,string>, req) - The description for the rate plan
- minGuaranteeType (string, req) enum: PM6Hold|CreditCard|Prepayment|Company - The minimum guarantee to be provided when this rate plan is booked so the reservation will be guaranteed to the guest
- priceCalculationMode (string) enum: Truncate|Round - The calculation mode is used when calculating the adults' surcharges and derived rates. Defaults to Truncate. Example: for a rate of 125.99 and a surcharge of +10%, when Truncate is selected, the result would be 125.99 + 12 = 137.99 When Round is selected, the result would be 125.99 + 12.60 = 138.59
- property ([EmbeddedPropertyModel](../../schemas/rateplan/EmbeddedPropertyModel.md), req)
  - id (string, req) - The property id
  - code (string, null) - The code for the property that can be shown in reports and table views
  - name (string, null) - The name for the property
  - description (string, ro, null) - The description for the property
- unitGroup ([EmbeddedUnitGroupModel](../../schemas/rateplan/EmbeddedUnitGroupModel.md), req)
  - id (string, req) - The unit group id
  - code (string, null) - The code for the unit group that can be shown in reports and table views
  - name (string, null) - The name for the unit group
  - description (string, null) - The description for the unit group
  - type (string, null) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - The unit group type
- cancellationPolicy ([EmbeddedCancellationPolicyModel](../../schemas/rateplan/EmbeddedCancellationPolicyModel.md), req)
  - id (string, req) - The cancellation policy id
  - code (string, null) - The code for the cancellation policy that can be shown in reports and table views
  - name (string, null) - The name for the cancellation policy
  - description (string, null) - The description for the cancellation policy
  - periodPriorToArrival ([PeriodModel](../../schemas/rateplan/PeriodModel.md))
- noShowPolicy ([EmbeddedNoShowPolicyModel](../../schemas/rateplan/EmbeddedNoShowPolicyModel.md), req)
  - id (string, req) - The no-show policy id
  - code (string, null) - The code for the no-show policy that can be shown in reports and table views
  - name (string, null) - The name for the no-show policy
  - description (string, null) - The description for the no-show policy
- channelCodes (array<string>, req) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel codes the rate plan is sold through
- accountingConfigs (array<[AccountingConfigModel](../../schemas/rateplan/AccountingConfigModel.md)>, req) - The collection of accounting configs with validity periods.
  - vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The VAT type
  - serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages - The service type
  - subAccountId (string, null) - The sub-accounts id
  - validFrom (string(date), req) - Which date this configuration is valid from
- promoCodes (array<string>, null) - The rate codes for promotional and hidden rates. If at least one code is set the rate will be not publicly visible anymore and only be offered when one of the promo codes is given in the offer request. For backward compatibility it is still not possible to set multiple promo codes.
- timeSliceDefinition ([EmbeddedTimeSliceDefinitionModel](../../schemas/rateplan/EmbeddedTimeSliceDefinitionModel.md), req)
  - id (string, req) - The time slice definition id
  - name (string, req) [len 1..] - The name for the time slice definition
  - template (string, req) enum: DayUse|OverNight - The template used by the time slice defintion
  - checkInTime (string, req) - The check-in time for reservations based on this rate plan
  - checkOutTime (string, req) - The check-out time for reservations based on this rate plan
- restrictions ([BookingRestrictionsModel](../../schemas/rateplan/BookingRestrictionsModel.md))
  - minAdvance ([PeriodModel](../../schemas/rateplan/PeriodModel.md))
  - maxAdvance ([PeriodModel](../../schemas/rateplan/PeriodModel.md))
  - lateBookingUntil (string, null) - Time of day until the late booking can be made for this rate plan Restrictions: - the time has to be between the check-in (excl.) and check-out time (excl.) - can only be set, if MinAdvance is not set
- bookingPeriods (array<[BookingPeriodModel](../../schemas/rateplan/BookingPeriodModel.md)>, null) - Time periods when the rate plan is bookable
  - from (string(date-time), req) - Start of booking period
  - to (string(date-time), req) - End of booking period
- isBookable (boolean, req) - Indicates whether the rate plan has an active booking period
- isSubjectToCityTax (boolean, req) - Whether the rate plan is subject to city tax or not. Default value is `true`
- pricingRule ([PricingRuleModel](../../schemas/rateplan/PricingRuleModel.md))
  - baseRatePlan ([EmbeddedRatePlanModel](../../schemas/rateplan/EmbeddedRatePlanModel.md), req)
  - type (string, req) enum: Absolute|Percent - The type used to control the calculation of the difference to the rates of the defined base rate plan
  - value (number(double), req) - The value used to control the calculation of the difference to the rates of the defined base rate plan. It can be a positive and a negative value
- isDerived (boolean, req) - Indicates whether the rates for this rate plan are derived from another rate plan
- derivationLevel (integer(int32), req) - Indicates the derivation level of the rate plan. When zero, it is a rate plan with manually managed prices.
- surcharges (array<[SurchargeModel](../../schemas/rateplan/SurchargeModel.md)>, null) - Additional charges for more than single occupancy. The percent or absolute value will be added to the manually defined or calculated derived rates.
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
- companies (array<[CompanyRatePlanModel](../../schemas/rateplan/CompanyRatePlanModel.md)>, null) - Companies that can use this rate plan
  - id (string, req) - Company ID that can use this rate plan
  - code (string, req) - The code of the company that can book this rate plan
  - corporateCode (string, req) - Company rate plan code, identifying the company + rate plan pair. Is used is offers.
  - name (string, req) [len 1..] - The name of the company that can book this rate plan
- ratesRange ([RatesRangeModel](../../schemas/rateplan/RatesRangeModel.md))
  - from (string(date), req) - The first date when the rate plan has rates set
  - to (string(date), req) - The last date when the rate plan has rates set
- marketSegment ([EmbeddedMarketSegmentModel](../../schemas/rateplan/EmbeddedMarketSegmentModel.md))
  - id (string, req) - The market segment id
  - code (string, null) - The market segment code
  - name (string, null) - The market segment name
- isArchived (boolean, null) - Whether the rate plan is archived or not

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [RatePlanModel](../../schemas/rateplan/RatePlanModel.md) ; needs: id <- [RateplanRate-plansGet](RateplanRate-plansGet.md), [RateplanRate-plansPost](RateplanRate-plansPost.md)
