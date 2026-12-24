# GET /rateplan/v1/services/$count
RateplanServices$countGet | service: rateplan | tag: Service | kind: read
Summary: Returns number of services.
Returns number of services
Auth: oauth2, any of scopes: services.read, setup.read, setup.manage, admin | fine-grained permission: core.services.read

## Parameters
- propertyId (query, string, opt) - Filter services by the specified property
- textSearch (query, string, opt) - This will filter all services for the provided free text. Currently it only looks up if the service name contains one of the provided values.
- onlySoldAsExtras (query, boolean, opt) - If set to true, return only services that can be sold as extras. Otherwise, it returns both, extras, and include-only.
- channelCodes (query, array<string>, opt) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel codes the service is sold through
- serviceTypes (query, array<string>, opt) enum: Other|Accommodation|FoodAndBeverages - The service types offered

## Responses
200 Success -> [CountModel](../../schemas/rateplan/CountModel.md)
- count (integer(int64), req)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CountModel](../../schemas/rateplan/CountModel.md) ; also used by: CountModel: [RateplanRate-plans$countGet](RateplanRate-plans_countGet.md), [RateplanRate-plansByIdRates$countGet](RateplanRate-plansByIdRates_countGet.md)
