# POST /booking/v1/bookings/{id}/reservations
BookingBookingsByIdReservationsPost | service: booking | tag: Booking | kind: write
Summary: Add one or multiple reservations to an existing booking.
Creates new reservations and adds them to an existing booking taking a list of reservations as input
Auth: oauth2, any of scopes: reservations.create, reservations.manage, admin | fine-grained permission: core.bookings.modify

## Parameters
- id (path, string, req) - Id of the booking the reservations should be attached to.
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [AddReservationsModel](../../schemas/booking/AddReservationsModel.md)
- reservations (array<[CreateReservationModel](../../schemas/booking/CreateReservationModel.md)>, req) - List of reservations to add to the existing booking
  - arrival (string, req) - Date and optional time of arrival
  - departure (string, req) - Date and optional time of departure. Cannot be more than 5 years after arrival.
  - adults (integer(int32), req) - Number of adults
  - childrenAges (array<integer(int32)>, null) - Ages of the children
  - comment (string, null) - Additional information and comments
  - guestComment (string, null) - Additional information and comments by the guest
  - externalCode (string, null) - Code in some system
  - channelCode (string, req) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - Distribution channel of the reservation. When set to ChannelManager, source is required. For all other channel codes, source must be omitted.
  - source (string, null) - Required when channelCode is ChannelManager and must exactly match one of the supported sources.
  - primaryGuest ([GuestModel](../../schemas/booking/GuestModel.md))
  - additionalGuests (array<[GuestModel](../../schemas/booking/GuestModel.md)>, null) - Additional guests of the reservation.
  - guaranteeType (string, null) enum: PM6Hold|CreditCard|Prepayment|Company - The guarantee that has to be applied for this reservation. It has to be the same or stronger than the minimum guarantee required by the selected rate plan
  - travelPurpose (string, null) enum: Business|Leisure - Purpose of the trip, leisure or business
  - timeSlices (array<[CreateReservationTimeSliceModel](../../schemas/booking/CreateReservationTimeSliceModel.md)>, req) - Gross prices including services and taxes for each time slice. They will be applied to the reservation timeslices in the order specified from arrival to departure
  - services (array<[BookReservationServiceModel](../../schemas/booking/BookReservationServiceModel.md)>, null) - Additional services (extras, add-ons) that should be added to the reservation
  - companyId (string, null) - Set this if this reservation belongs to a company
  - corporateCode (string, null) - Corporate code provided during creation. Used to find offers during amend.
  - prePaymentAmount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md))
  - commission ([CommissionModel](../../schemas/booking/CommissionModel.md))
  - promoCode (string, null) - The promo code associated with a certain special offer
  - externalReferences ([CreateExternalReferencesModel](../../schemas/booking/CreateExternalReferencesModel.md))
  - registeredCard ([RegisteredCardModel](../../schemas/booking/RegisteredCardModel.md))
- transactionReference (string, null) - The reference of a payment transaction. This should be set when a payment transaction has been initiated and should be used to complete the transaction upon reservation creation. When set, the payment transaction completion is always triggered regardless of the reservation guarantee type and payment automation settings.

## Responses
201 All new reservations were created and added to the booking. -> [ReservationsCreatedModel](../../schemas/booking/ReservationsCreatedModel.md) [headers: Location]
- reservationIds (array<[ReservationCreatedModel](../../schemas/booking/ReservationCreatedModel.md)>, req) - List of ids for newly created reservations
  - id (string, req) - Id of the reservation

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [AddReservationsModel](../../schemas/booking/AddReservationsModel.md), [ReservationsCreatedModel](../../schemas/booking/ReservationsCreatedModel.md) ; also used by: AddReservationsModel: [BookingBookingsByIdReservations$forcePost](BookingBookingsByIdReservations_forcePost.md) | ReservationsCreatedModel: [BookingBookingsByIdReservations$forcePost](BookingBookingsByIdReservations_forcePost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md) ; needs: id <- [BookingBookings$forcePost](BookingBookings_forcePost.md), [BookingBookingsGet](BookingBookingsGet.md), [BookingBookingsPost](BookingBookingsPost.md) ; feeds: [AvailabilityReservationsByIdUnitsGet](../availability/AvailabilityReservationsByIdUnitsGet.md), [BookingReservation-actionsByIdAdd-city-taxPut](BookingReservation-actionsByIdAdd-city-taxPut.md), [BookingReservation-actionsByIdAmend$forcePut](BookingReservation-actionsByIdAmend_forcePut.md), [BookingReservation-actionsByIdAmendPut](BookingReservation-actionsByIdAmendPut.md), [BookingReservation-actionsByIdAssign-unitByUnitIdPut](BookingReservation-actionsByIdAssign-unitByUnitIdPut.md), [BookingReservation-actionsByIdAssign-unitPut](BookingReservation-actionsByIdAssign-unitPut.md), +18 more
