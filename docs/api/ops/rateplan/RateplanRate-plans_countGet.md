# GET /rateplan/v1/rate-plans/$count
RateplanRate-plans$countGet | service: rateplan | tag: RatePlan | kind: read
Summary: Returns number of rate plans
Returns number of rate plans matching the filter criteria, and depending on client scopes
If a client has no additional scopes, only public rate plans are counted.
The 'rateplans.read-corporate' scope adds corporate rate plans to the result number.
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

## Responses
200 Success -> [CountModel](../../schemas/rateplan/CountModel.md)
- count (integer(int64), req)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CountModel](../../schemas/rateplan/CountModel.md) ; also used by: CountModel: [RateplanRate-plansByIdRates$countGet](RateplanRate-plansByIdRates_countGet.md), [RateplanServices$countGet](RateplanServices_countGet.md)
