# booking/StayOffersModel
type: object | 2 ops

## Fields
- property ([EmbeddedPropertyModel](EmbeddedPropertyModel.md), req)
- offers (array<[OfferModel](OfferModel.md)>, req) - List of offered unit groups with rates

Used by (response): [BookingOffersGet](../../ops/booking/BookingOffersGet.md), [BookingRate-plan-offersGet](../../ops/booking/BookingRate-plan-offersGet.md)
