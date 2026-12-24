# GET /booking/v1/offer-index
BookingOffer-indexGet | service: booking | tag: Offer | kind: read
Summary: Returns offers with rates and availabilities for the specified range.
Calculates and returns offers per time slice for a specific rate plan, arrival and departure date.
Each time slice is priced as its own arrival, independent of the requested range.
Prices are for adults only.
Auth: oauth2, any of scopes: offer-index.read, offers.read, admin | fine-grained permission: core.offers.read

## Parameters
- ratePlanId (query, string, req)
- from (query, string, req)
- to (query, string, req)
- channelCode (query, string, req) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Success. -> [TimeSliceListModel](../../schemas/booking/TimeSliceListModel.md)
- timeSlices (array<[TimeSliceItemModel](../../schemas/booking/TimeSliceItemModel.md)>, null) - List of time slices
  - from (string(date-time), req) - Date and time the time slice begins
  - to (string(date-time), req) - Date and time the time slice ends
  - offers (array<[TimeSliceOfferItemModel](../../schemas/booking/TimeSliceOfferItemModel.md)>, null) - List of offers for this time slice
- count (integer(int64), req) - Total count of items
204 There are no rates for the specified parameters.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [TimeSliceListModel](../../schemas/booking/TimeSliceListModel.md) ; needs: ratePlanId <- [RateplanRate-plansGet](../rateplan/RateplanRate-plansGet.md), [RateplanRate-plansPost](../rateplan/RateplanRate-plansPost.md)
