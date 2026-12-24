# PUT /booking/v1/reservation-actions/{id}/amend/$force
BookingReservation-actionsByIdAmend$forcePut | service: booking | tag: ReservationActions | kind: write
Summary: Allows you to amend the stay details of a reservation regardless of availability or restrictions.
Modifies the stay-related data of a reservation.
If a reservation is 'Confirmed', you can change all fields.
If a reservation is 'InHouse', only changes to future time slices are possible.
Changes to reservations that are in the status 'CheckedOut' or 'Canceled' are not possible at all.
Regardless of requote value, the prices for time slices will be re-quoted based on current prices
- rate plan changes
- reservation is part of a block. The current rates of the block will be applied.
Auth: oauth2, any of scopes: reservations.force-manage, admin | fine-grained permission: core.reservations.modify.force

## Parameters
- id (path, string, req) - Id of the reservation that should be modified

## Request body (required): [DesiredStayDetailsModel](../../schemas/booking/DesiredStayDetailsModel.md)
- arrival (string, req) - Date and optional time of arrival
- departure (string, req) - Date and optional time of departure. Cannot be more than 5 years after arrival.
- adults (integer(int32), req) - Number of adults
- childrenAges (array<integer(int32)>, null) - Ages of the children
- requote (boolean, null) - Whether the prices for time slices with no change to the rate plan should be re-quoted based on current prices, or if only additions like change of number of adults should be calculated. If a reservation is part of a block, the time slices prices will always be re-quoted to the current price of the block. Defaults to 'false'.
- timeSlices (array<[DesiredTimeSliceModel](../../schemas/booking/DesiredTimeSliceModel.md)>, req) - The list of time slices
  - ratePlanId (string, req) - The rate plan id for this time slice
  - totalGrossAmount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md))

## Responses
204 The reservation has been changed.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [DesiredStayDetailsModel](../../schemas/booking/DesiredStayDetailsModel.md) ; also used by: DesiredStayDetailsModel: [BookingReservation-actionsByIdAmendPut](BookingReservation-actionsByIdAmendPut.md) ; needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
