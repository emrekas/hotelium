# GET /booking/v1/reservations/{id}/offers
BookingReservationsByIdOffersGet | service: booking | tag: Reservation | kind: read
Summary: Returns offers for one specific reservation.
Calculates and returns offers for amending a specific reservation.
Auth: oauth2, any of scopes: offers.read, reservations.manage, admin | fine-grained permission: core.reservations.read

## Parameters
- id (path, string, req) - Id of the reservation to be amended.
- arrival (query, string, opt) - Date and optional time of arrival
- departure (query, string, opt) - Date and optional time of departure. Cannot be more than 5 years after arrival.
- adults (query, integer(int32), opt) - Number of adults
- childrenAges (query, array<integer(int32)>, opt) - Ages of children
- channelCode (query, string, opt) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel code used to filter the rate plans
- promoCode (query, string, opt) - The promo code associated with a certain special offer, like corporate rate
- corporateCode (query, string, opt) - The code associated with a corporate rate
- requote (query, boolean, opt) - Whether the offers should be re-quoted based on current prices, or only additions like change of number of adults should be calculated. Defaults to 'false'
- includeUnavailable (query, boolean, opt) - Return also offers that are currently not publicly bookable as restrictions are violated. By default only available offers are returned
- unitGroupIds (query, array<string>, opt) - The list of unit groups used to filter the offers.

## Responses
200 Success -> [ReservationStayOffersModel](../../schemas/booking/ReservationStayOffersModel.md)
- property ([EmbeddedPropertyModel](../../schemas/booking/EmbeddedPropertyModel.md), req)
  - id (string, req) - The property id
  - code (string, null) - The code for the property that can be shown in reports and table views
  - name (string, null) - The name for the property
  - description (string, ro, null) - The description for the property
- offers (array<[ReservationStayOfferModel](../../schemas/booking/ReservationStayOfferModel.md)>, req) - List of offered unit groups with rates
  - arrival (string(date-time), req) - The earliest arrival date and time for this offer
  - departure (string(date-time), req) - The latest departure date and time for this offer
  - minGuaranteeType (string, req) enum: PM6Hold|CreditCard|Prepayment|Company - The minimum guarantee type for this offer
  - availableUnits (integer(int32), req) - The number of available units for that offer
  - totalGrossAmount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - cancellationFee ([OfferCancellationFeeModel](../../schemas/booking/OfferCancellationFeeModel.md), req)
  - noShowFee ([OfferNoShowFeeModel](../../schemas/booking/OfferNoShowFeeModel.md), req)
  - timeSlices (array<[ReservationStayOfferTimeSliceModel](../../schemas/booking/ReservationStayOfferTimeSliceModel.md)>, req) - The breakdown for each time slice for this offer
  - services (array<[ServiceOfferModel](../../schemas/booking/ServiceOfferModel.md)>, null) - The breakdown for extra services reserved for this offer
  - fees (array<[OfferFeeModel](../../schemas/booking/OfferFeeModel.md)>, null) - The details of the fees that will be added on top of the Apaleo.Api.Modules.Booking.Models.Offer.StayOffer.ReservationStayOfferModel.TotalGrossAmount when creating the reservation
  - taxDetails (array<[TaxDetailModel](../../schemas/booking/TaxDetailModel.md)>, req) - Tax breakdown, displaying net and tax amount for each VAT type
  - validationMessages (array<[OfferValidationMessageModel](../../schemas/booking/OfferValidationMessageModel.md)>, null) - Validation rules that were applied to the offer and show the reason why the offer is not bookable
  - companyId (string, null) - ID of the company the offer is created for
  - corporateCode (string, null) - The corporate rate code the offer is created for
  - isCorporate (boolean, req) - Whether the offer is for a corporate rate plan
  - cityTaxes (array<[OfferCityTaxModel](../../schemas/booking/OfferCityTaxModel.md)>, null) - Details of city taxes for this offer, if any
204 There are no available offers for the specified parameters.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [ReservationStayOffersModel](../../schemas/booking/ReservationStayOffersModel.md) ; needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
