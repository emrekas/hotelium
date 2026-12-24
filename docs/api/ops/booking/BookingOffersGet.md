# GET /booking/v1/offers
BookingOffersGet | service: booking | tag: Offer | kind: read
Summary: Returns offers for one specific stay.
Calculates and returns available offers for a specific property, arrival and departure date.
Auth: oauth2, any of scopes: offers.read, reservations.manage, admin | fine-grained permission: core.offers.read

## Parameters
- propertyId (query, string, req) - The property ID
- arrival (query, string, req) - Date and optional time of arrival
- departure (query, string, req) - Date and optional time of departure. Cannot be more than 5 years after arrival.
- timeSliceTemplate (query, string, opt) enum: DayUse|OverNight - The time slice template used to filter the rate plans, defaults to 'over night'
- timeSliceDefinitionIds (query, array<string>, opt) - Time slice definition IDs, used to filter rate plans
- unitGroupIds (query, array<string>, opt) - Unit group IDs, used to filter rate plans
- unitGroupTypes (query, array<string>, opt) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - Unit group types, used to filter rate plans
- channelCode (query, string, opt) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - Channel code, used to filter the rate plans
- promoCode (query, string, opt) - The promo code associated with a certain special offer
- corporateCode (query, string, opt) - The code associated with a corporate rate
- adults (query, integer(int32), req) - The number of adults you want offers for
- childrenAges (query, array<integer(int32)>, opt) - The ages of the children you want offers for
- includeUnavailable (query, boolean, opt) - Return also offers that are currently not publicly bookable as restrictions are violated. By default only available offers are returned

## Responses
200 Success. -> [StayOffersModel](../../schemas/booking/StayOffersModel.md)
- property ([EmbeddedPropertyModel](../../schemas/booking/EmbeddedPropertyModel.md), req)
  - id (string, req) - The property id
  - code (string, null) - The code for the property that can be shown in reports and table views
  - name (string, null) - The name for the property
  - description (string, ro, null) - The description for the property
- offers (array<[OfferModel](../../schemas/booking/OfferModel.md)>, req) - List of offered unit groups with rates
  - arrival (string(date-time), req) - The earliest arrival date and time for this offer
  - departure (string(date-time), req) - The latest departure date and time for this offer
  - unitGroup ([OfferUnitGroupModel](../../schemas/booking/OfferUnitGroupModel.md), req)
  - minGuaranteeType (string, req) enum: PM6Hold|CreditCard|Prepayment|Company - The minimum guarantee type for this offer
  - availableUnits (integer(int32), req) - The number of available units for that offer
  - ratePlan ([EmbeddedRatePlanModel](../../schemas/booking/EmbeddedRatePlanModel.md), req)
  - totalGrossAmount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - cancellationFee ([OfferCancellationFeeModel](../../schemas/booking/OfferCancellationFeeModel.md), req)
  - noShowFee ([OfferNoShowFeeModel](../../schemas/booking/OfferNoShowFeeModel.md), req)
  - timeSlices (array<[OfferTimeSliceModel](../../schemas/booking/OfferTimeSliceModel.md)>, req) - The breakdown for each time slice for this offer
  - services (array<[ServiceOfferModel](../../schemas/booking/ServiceOfferModel.md)>, null) - The list of the mandatory services for this offer. Such services will be automatically booked when booking this offer
  - fees (array<[OfferFeeModel](../../schemas/booking/OfferFeeModel.md)>, null) - The details of the fees that will be added on top of the Apaleo.Api.Modules.Booking.Models.Offer.StayOffer.OfferModel.TotalGrossAmount when creating the booking
  - taxDetails (array<[TaxDetailModel](../../schemas/booking/TaxDetailModel.md)>, req) - Tax breakdown, displaying net and tax amount for each VAT type
  - validationMessages (array<[OfferValidationMessageModel](../../schemas/booking/OfferValidationMessageModel.md)>, null) - Validation rules that were applied to the offer and show the reason why the offer is not bookable
  - companyId (string, null) - ID of the company the offer is created for
  - corporateCode (string, null) - The corporate rate code the offer is created for
  - isCorporate (boolean, req) - Whether the offer is for a corporate rate plan
  - prePaymentAmount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - cityTaxes (array<[OfferCityTaxModel](../../schemas/booking/OfferCityTaxModel.md)>, null) - Details of city taxes for this offer, if any
204 There are no available offers for the specified parameters.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [StayOffersModel](../../schemas/booking/StayOffersModel.md) ; also used by: StayOffersModel: [BookingRate-plan-offersGet](BookingRate-plan-offersGet.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
