# PUT /booking/v1/reservation-actions/{id}/book-service/$force
BookingReservation-actionsByIdBook-service$forcePut | service: booking | tag: ReservationActions | kind: write
Summary: Book the service for a specific reservation regardless of availability.
Use this to book a service for a specific reservation.
Please note that when dates are specified, all desired dates must be specified or they will be removed if not posted to the folio.
When an amount is specified, it is the price before taxes on services and before sales taxes, but including VAT, so those taxes are added on top of it.
When an amount is omitted, the price is taken from the service configuration and matches the amount the service offer returns: sales taxes are added on top of it, while taxes on services have already been deducted from it and are reported separately.
Auth: oauth2, any of scopes: reservations.manage, admin | fine-grained permission: core.reservations.modify.force

## Parameters
- id (path, string, req) - Id of the reservation.

## Request body (required): [BookReservationServiceModel](../../schemas/booking/BookReservationServiceModel.md)
- serviceId (string, req) - The id of the service you want to book
- count (integer(int32), null) - The number of services to book for each service date. It defaults to the service offer count when not specified.
- amount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md))
  - amount (number(double), req)
  - currency (string, req)
- dates (array<[Date](../../schemas/booking/Date.md)>, null) - The optional dates you want to book the service for; if not specified the default service pattern will be used (e.g. whole stay).
  - serviceDate (string(date), req) - The date the service is delivered
  - count (integer(int32), null) - The number of services to book for this date. It defaults to the service offer count when not specified.
  - amount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md))

## Responses
204 Booking of the service for the reservation was successful.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [BookReservationServiceModel](../../schemas/booking/BookReservationServiceModel.md) ; also used by: BookReservationServiceModel: [BookingReservation-actionsByIdBook-servicePut](BookingReservation-actionsByIdBook-servicePut.md) ; needs: body.serviceId <- [RateplanServicesGet](../rateplan/RateplanServicesGet.md), [RateplanServicesPost](../rateplan/RateplanServicesPost.md); id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
