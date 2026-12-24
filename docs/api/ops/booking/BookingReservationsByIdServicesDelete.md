# DELETE /booking/v1/reservations/{id}/services
BookingReservationsByIdServicesDelete | service: booking | tag: Reservation | kind: destructive
Summary: Removes a service from a reservation.
Removes a service from a reservation. The service will not be removed if it is mandatory, already posted or if the service date is in the past.
Auth: oauth2, any of scopes: reservations.manage, admin | fine-grained permission: core.reservations.modify

## Parameters
- id (path, string, req) - Id of the reservation.
- serviceId (query, string, req) - The id of the service to delete

## Responses
204 Success

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md); serviceId <- [RateplanServicesGet](../rateplan/RateplanServicesGet.md), [RateplanServicesPost](../rateplan/RateplanServicesPost.md)
