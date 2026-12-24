# booking/OfferModel
type: object | 2 ops

## Fields
- arrival (string(date-time), req) - The earliest arrival date and time for this offer
- departure (string(date-time), req) - The latest departure date and time for this offer
- unitGroup ([OfferUnitGroupModel](OfferUnitGroupModel.md), req)
- minGuaranteeType (string, req) enum: PM6Hold|CreditCard|Prepayment|Company - The minimum guarantee type for this offer
- availableUnits (integer(int32), req) - The number of available units for that offer
- ratePlan ([EmbeddedRatePlanModel](EmbeddedRatePlanModel.md), req)
- totalGrossAmount ([MonetaryValueModel](MonetaryValueModel.md), req)
- cancellationFee ([OfferCancellationFeeModel](OfferCancellationFeeModel.md), req)
- noShowFee ([OfferNoShowFeeModel](OfferNoShowFeeModel.md), req)
- timeSlices (array<[OfferTimeSliceModel](OfferTimeSliceModel.md)>, req) - The breakdown for each time slice for this offer
- services (array<[ServiceOfferModel](ServiceOfferModel.md)>, null) - The list of the mandatory services for this offer. Such services will be automatically booked when booking this offer
- fees (array<[OfferFeeModel](OfferFeeModel.md)>, null) - The details of the fees that will be added on top of the Apaleo.Api.Modules.Booking.Models.Offer.StayOffer.OfferModel.TotalGrossAmount when creating the booking
- taxDetails (array<[TaxDetailModel](TaxDetailModel.md)>, req) - Tax breakdown, displaying net and tax amount for each VAT type
- validationMessages (array<[OfferValidationMessageModel](OfferValidationMessageModel.md)>, null) - Validation rules that were applied to the offer and show the reason why the offer is not bookable
- companyId (string, null) - ID of the company the offer is created for
- corporateCode (string, null) - The corporate rate code the offer is created for
- isCorporate (boolean, req) - Whether the offer is for a corporate rate plan
- prePaymentAmount ([MonetaryValueModel](MonetaryValueModel.md), req)
- cityTaxes (array<[OfferCityTaxModel](OfferCityTaxModel.md)>, null) - Details of city taxes for this offer, if any

Nested in: [StayOffersModel](StayOffersModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/OfferModel`
