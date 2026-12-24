# GET /booking/v1/service-offers
BookingService-offersGet | service: booking | tag: Offer | kind: read
Summary: Returns service offers for one specific stay.
Auth: oauth2, any of scopes: offers.read, reservations.manage, admin | fine-grained permission: core.offers.read

## Parameters
- ratePlanId (query, string, req) - The rate plan ID
- arrival (query, string, req) - Date and optional time of arrival
- departure (query, string, req) - Date and optional time of departure. Cannot be more than 5 years after arrival.
- channelCode (query, string, opt) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel code used to filter the services
- adults (query, integer(int32), req) - The number of adults you want offers for
- childrenAges (query, array<integer(int32)>, opt) - The ages of the children you want offers for
- onlyDefaultDates (query, boolean, opt) - Depending on the postNextDay setting of a service it will be posted before or after midnight. Breakfast is usually delivered on the next morning, having 'postNextDay' set to true. Its 'default dates' are from the day after arrival until the departure day. For services like dinner 'postNextDay' is false, and default dates are day of arrival until one day before departure. With this query parameter set to 'false', you can also ask for dates outside of those default dates. It defaults to true.
- includeUnavailable (query, boolean, opt) - Return also offers that are currently not publicly bookable as restrictions are violated. By default only available offers are returned

## Responses
200 Success. -> [ServiceOffersModel](../../schemas/booking/ServiceOffersModel.md)
- services (array<[ServiceOfferModel](../../schemas/booking/ServiceOfferModel.md)>, req)
  - service ([ServiceModel](../../schemas/booking/ServiceModel.md), req)
  - count (integer(int32), req) - The default count of offered services. For services whose pricing unit is 'Person' it will be based on the adults and children specified, otherwise 1.
  - availableCount (integer(int32), null) - The number of services available.
  - totalAmount ([AmountModel](../../schemas/booking/AmountModel.md), req)
  - prePaymentAmount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - fees (array<[OfferFeeModel](../../schemas/booking/OfferFeeModel.md)>, null) - The details of the fees that will be added on top of the Apaleo.Api.Modules.Booking.Models.Offer.ServiceOffer.ServiceOfferModel.TotalAmount when booking the service
  - dates (array<[ServiceOfferItemModel](../../schemas/booking/ServiceOfferItemModel.md)>, req) - The dates the service will be delivered with its price
  - validationMessages (array<[OfferValidationMessageModel](../../schemas/booking/OfferValidationMessageModel.md)>, null) - Validation rules that were applied to the offer and show the reason why the offer is not bookable
204 There are no available offers for the specified parameters.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [ServiceOffersModel](../../schemas/booking/ServiceOffersModel.md) ; also used by: ServiceOffersModel: [BookingReservationsByIdService-offersGet](BookingReservationsByIdService-offersGet.md) ; needs: ratePlanId <- [RateplanRate-plansGet](../rateplan/RateplanRate-plansGet.md), [RateplanRate-plansPost](../rateplan/RateplanRate-plansPost.md)
