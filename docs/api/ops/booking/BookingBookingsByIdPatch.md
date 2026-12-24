# PATCH /booking/v1/bookings/{id}
BookingBookingsByIdPatch | service: booking | tag: Booking | kind: write
Summary: Allows to modify certain booking properties
Here is the list of operations that are currently allowed:
- Add, replace and remove PaymentAccount
- Add, replace and remove RegisteredCard
- Add, replace and remove Comment
- Add, replace and remove BookerComment
- Copy PaymentAccount, Comment and BookerComment from the booking to any reservation, or the other way around
- Replace Booker
Auth: oauth2, any of scopes: reservations.manage, admin | fine-grained permission: core.bookings.modify

## Parameters
- id (path, string, req) - Id of the booking to be modified.

## Request body (required): array<[Operation](../../schemas/booking/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/booking/Operation.md) ; also used by: Operation: [BookingBlocksByIdPatch](BookingBlocksByIdPatch.md), [BookingGroupsByIdPatch](BookingGroupsByIdPatch.md), [BookingReservationsByIdPatch](BookingReservationsByIdPatch.md) ; needs: id <- [BookingBookings$forcePost](BookingBookings_forcePost.md), [BookingBookingsGet](BookingBookingsGet.md), [BookingBookingsPost](BookingBookingsPost.md)
