# booking/BookReservationServiceModel
type: object | 7 ops

## Fields
- serviceId (string, req) - The id of the service you want to book
- count (integer(int32), null) - The number of services to book for each service date. It defaults to the service offer count when not specified.
- amount ([MonetaryValueModel](MonetaryValueModel.md))
- dates (array<[Date](Date.md)>, null) - The optional dates you want to book the service for; if not specified the default service pattern will be used (e.g. whole stay).

Example: {"dates":[{"amount":{"amount":25,"currency":"EUR"},"serviceDate":"2026-11-17"},{"serviceDate":"2026-11-18"}],"serviceId":"MUC-SPA"}

Used by (request): [BookingReservation-actionsByIdBook-service$forcePut](../../ops/booking/BookingReservation-actionsByIdBook-service_forcePut.md), [BookingReservation-actionsByIdBook-servicePut](../../ops/booking/BookingReservation-actionsByIdBook-servicePut.md)
Nested in: [CreateReservationModel](CreateReservationModel.md), [PickUpReservationModel](PickUpReservationModel.md)
Reaches 7 operation(s) through nesting; run `tools/spec uses booking/BookReservationServiceModel`
