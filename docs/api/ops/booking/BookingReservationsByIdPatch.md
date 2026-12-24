# PATCH /booking/v1/reservations/{id}
BookingReservationsByIdPatch | service: booking | tag: Reservation | kind: write
Summary: Allows to modify certain reservation properties
Here is the list of operations that are currently allowed:
- Add, replace and remove Comment
- Add, replace and remove GuestComment
- Add, replace and remove PaymentAccount
- Add, replace and remove RegisteredCard
- Add, replace and remove TravelPurpose
- Add, replace and remove AdditionalGuests
- Add a company (using company/Id, and only if not already set)
- Add, replace and remove Commission
- Replace PrimaryGuest
- Remove ValidationMessages
- Add, replace and remove MarketSegment
- Replace IsOpenForCharges
- Replace IsPreCheckedIn
Auth: oauth2, any of scopes: reservations.manage, admin | fine-grained permission: core.reservations.modify

## Parameters
- id (path, string, req) - Id of the reservation to be modified.

## Request body (required): array<[Operation](../../schemas/booking/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/booking/Operation.md) ; also used by: Operation: [BookingBlocksByIdPatch](BookingBlocksByIdPatch.md), [BookingBookingsByIdPatch](BookingBookingsByIdPatch.md), [BookingGroupsByIdPatch](BookingGroupsByIdPatch.md) ; needs: id <- [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md), [BookingReservationsGet](BookingReservationsGet.md)
