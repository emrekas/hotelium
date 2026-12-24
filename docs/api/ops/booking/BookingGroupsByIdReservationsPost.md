# POST /booking/v1/groups/{id}/reservations
BookingGroupsByIdReservationsPost | service: booking | tag: Group | kind: write
Summary: Add one or multiple reservations to an existing group booking using blocked inventory.
Creates new reservations and adds them to an existing group booking taking a list of reservations as input
Auth: oauth2, any of scopes: groups.manage, reservations.manage, admin | fine-grained permission: core.groups.modify

## Parameters
- id (path, string, req) - Id of the group booking the reservations should be attached to.
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [PickUpReservationsModel](../../schemas/booking/PickUpReservationsModel.md)
- reservations (array<[PickUpReservationModel](../../schemas/booking/PickUpReservationModel.md)>, req) - List of reservations to pick up to the existing group booking
  - blockId (string, req) - ID of the block
  - services (array<[BookReservationServiceModel](../../schemas/booking/BookReservationServiceModel.md)>, null) - Additional services (extras, add-ons) that should be added to the reservation
  - arrival (string, req) - Date of arrival and the optional time with UTC offset
  - departure (string, req) - Date of departure and the optional time with UTC offset
  - adults (integer(int32), req) - Number of adults
  - childrenAges (array<integer(int32)>, null) - The ages of the children
  - comment (string, null) - Additional information and comments
  - guestComment (string, null) - Additional information and comment by the guest
  - primaryGuest ([GuestModel](../../schemas/booking/GuestModel.md))
  - additionalGuests (array<[GuestModel](../../schemas/booking/GuestModel.md)>, null) - Additional guests of the reservation.
  - travelPurpose (string, null) enum: Business|Leisure - The purpose of the trip, leisure or business

## Responses
201 All new reservations were created and added to the group booking. -> [ReservationsCreatedModel](../../schemas/booking/ReservationsCreatedModel.md) [headers: Location]
- reservationIds (array<[ReservationCreatedModel](../../schemas/booking/ReservationCreatedModel.md)>, req) - List of ids for newly created reservations
  - id (string, req) - Id of the reservation

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [PickUpReservationsModel](../../schemas/booking/PickUpReservationsModel.md), [ReservationsCreatedModel](../../schemas/booking/ReservationsCreatedModel.md) ; also used by: ReservationsCreatedModel: [BookingBookingsByIdReservations$forcePost](BookingBookingsByIdReservations_forcePost.md), [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md) ; needs: id <- [BookingGroupsGet](BookingGroupsGet.md), [BookingGroupsPost](BookingGroupsPost.md) ; feeds: [AvailabilityReservationsByIdUnitsGet](../availability/AvailabilityReservationsByIdUnitsGet.md), [BookingReservation-actionsByIdAdd-city-taxPut](BookingReservation-actionsByIdAdd-city-taxPut.md), [BookingReservation-actionsByIdAmend$forcePut](BookingReservation-actionsByIdAmend_forcePut.md), [BookingReservation-actionsByIdAmendPut](BookingReservation-actionsByIdAmendPut.md), [BookingReservation-actionsByIdAssign-unitByUnitIdPut](BookingReservation-actionsByIdAssign-unitByUnitIdPut.md), [BookingReservation-actionsByIdAssign-unitPut](BookingReservation-actionsByIdAssign-unitPut.md), +18 more
