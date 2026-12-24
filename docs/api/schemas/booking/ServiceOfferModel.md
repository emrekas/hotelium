# booking/ServiceOfferModel
type: object | 5 ops

## Fields
- service ([ServiceModel](ServiceModel.md), req)
- count (integer(int32), req) - The default count of offered services. For services whose pricing unit is 'Person' it will be based on the adults and children specified, otherwise 1.
- availableCount (integer(int32), null) - The number of services available.
- totalAmount ([AmountModel](AmountModel.md), req)
- prePaymentAmount ([MonetaryValueModel](MonetaryValueModel.md), req)
- fees (array<[OfferFeeModel](OfferFeeModel.md)>, null) - The details of the fees that will be added on top of the Apaleo.Api.Modules.Booking.Models.Offer.ServiceOffer.ServiceOfferModel.TotalAmount when booking the service
- dates (array<[ServiceOfferItemModel](ServiceOfferItemModel.md)>, req) - The dates the service will be delivered with its price
- validationMessages (array<[OfferValidationMessageModel](OfferValidationMessageModel.md)>, null) - Validation rules that were applied to the offer and show the reason why the offer is not bookable

Nested in: [OfferModel](OfferModel.md), [ReservationStayOfferModel](ReservationStayOfferModel.md), [ServiceOffersModel](ServiceOffersModel.md)
Reaches 5 operation(s) through nesting; run `tools/spec uses booking/ServiceOfferModel`
