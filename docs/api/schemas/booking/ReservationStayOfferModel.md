# booking/ReservationStayOfferModel
type: object | 1 op

## Fields
- arrival (string(date-time), req) - The earliest arrival date and time for this offer
- departure (string(date-time), req) - The latest departure date and time for this offer
- minGuaranteeType (string, req) enum: PM6Hold|CreditCard|Prepayment|Company - The minimum guarantee type for this offer
- availableUnits (integer(int32), req) - The number of available units for that offer
- totalGrossAmount ([MonetaryValueModel](MonetaryValueModel.md), req)
- cancellationFee ([OfferCancellationFeeModel](OfferCancellationFeeModel.md), req)
- noShowFee ([OfferNoShowFeeModel](OfferNoShowFeeModel.md), req)
- timeSlices (array<[ReservationStayOfferTimeSliceModel](ReservationStayOfferTimeSliceModel.md)>, req) - The breakdown for each time slice for this offer
- services (array<[ServiceOfferModel](ServiceOfferModel.md)>, null) - The breakdown for extra services reserved for this offer
- fees (array<[OfferFeeModel](OfferFeeModel.md)>, null) - The details of the fees that will be added on top of the Apaleo.Api.Modules.Booking.Models.Offer.StayOffer.ReservationStayOfferModel.TotalGrossAmount when creating the reservation
- taxDetails (array<[TaxDetailModel](TaxDetailModel.md)>, req) - Tax breakdown, displaying net and tax amount for each VAT type
- validationMessages (array<[OfferValidationMessageModel](OfferValidationMessageModel.md)>, null) - Validation rules that were applied to the offer and show the reason why the offer is not bookable
- companyId (string, null) - ID of the company the offer is created for
- corporateCode (string, null) - The corporate rate code the offer is created for
- isCorporate (boolean, req) - Whether the offer is for a corporate rate plan
- cityTaxes (array<[OfferCityTaxModel](OfferCityTaxModel.md)>, null) - Details of city taxes for this offer, if any

Nested in: [ReservationStayOffersModel](ReservationStayOffersModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses booking/ReservationStayOfferModel`
