# GET /booking/v1/reservations/{id}/services
BookingReservationsByIdServicesGet | service: booking | tag: Reservation | kind: read
Summary: Returns the services booked for a specific reservation.
Returns the services booked for a specific reservation.
Auth: oauth2, any of scopes: reservations.read, reservations.manage, admin | fine-grained permission: core.reservations.read

## Parameters
- id (path, string, req) - Id of the reservation.

## Responses
200 Success -> [ReservationServiceListModel](../../schemas/booking/ReservationServiceListModel.md)
- services (array<[ReservationServiceItemModel](../../schemas/booking/ReservationServiceItemModel.md)>, req) - The list of services booked for the reservation
  - service ([ServiceModel](../../schemas/booking/ServiceModel.md), req)
  - totalAmount ([AmountModel](../../schemas/booking/AmountModel.md), req)
  - dates (array<[ServiceDateItemModel](../../schemas/booking/ServiceDateItemModel.md)>, req) - The dates the service will be delivered with its price
- count (integer(int64), req) - Total count of items
204 There are no booked services for the specified reservation.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [ReservationServiceListModel](../../schemas/booking/ReservationServiceListModel.md) ; needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
