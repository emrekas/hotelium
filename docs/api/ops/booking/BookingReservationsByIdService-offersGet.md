# GET /booking/v1/reservations/{id}/service-offers
BookingReservationsByIdService-offersGet | service: booking | tag: Reservation | kind: read
Summary: Returns service offers for one specific reservation.
Calculates and returns service offers for a specific reservation.
Auth: oauth2, any of scopes: offers.read, reservations.manage, admin | fine-grained permission: core.reservations.read

## Parameters
- id (path, string, req) - Id of the reservation.
- channelCode (query, string, opt) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel code used to filter the services
- onlyDefaultDates (query, boolean, opt) - Depending on the postNextDay setting of a service it will by default be posted before or after midnight. Breakfast is usually delivered on the next morning, so all the dates from the day after arrival to the departure day are default dates and will have this flag set to true. For services like a dinner it is the other way around. With this query parameter, you can also ask for the dates, that usually the service will not be booked. It defaults to true.
- includeUnavailable (query, boolean, opt) - Return also offers that are currently not publicly bookable as restrictions are violated. By default only available offers are returned

## Responses
200 Success -> [ServiceOffersModel](../../schemas/booking/ServiceOffersModel.md)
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

Related: schemas: [ServiceOffersModel](../../schemas/booking/ServiceOffersModel.md) ; also used by: ServiceOffersModel: [BookingService-offersGet](BookingService-offersGet.md) ; needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
