# booking/ReservationStayOffersModel
type: object | 1 op

## Fields
- property ([EmbeddedPropertyModel](EmbeddedPropertyModel.md), req)
- offers (array<[ReservationStayOfferModel](ReservationStayOfferModel.md)>, req) - List of offered unit groups with rates

Used by (response): [BookingReservationsByIdOffersGet](../../ops/booking/BookingReservationsByIdOffersGet.md)
