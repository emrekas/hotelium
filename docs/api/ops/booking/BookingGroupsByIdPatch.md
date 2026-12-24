# PATCH /booking/v1/groups/{id}
BookingGroupsByIdPatch | service: booking | tag: Group | kind: write
Summary: Allows to modify certain group booking properties
Here is the list of operations that are currently allowed:
- Add and replace Name
- Add, replace and remove Comment
- Add, replace and remove BookerComment
- Add, replace and remove PaymentAccount
- Add, replace and remove PropertyIds
- Replace Booker
Auth: oauth2, any of scopes: groups.manage, reservations.manage, admin | fine-grained permission: core.groups.modify

## Parameters
- id (path, string, req) - Id of the group booking to be modified.

## Request body (required): array<[Operation](../../schemas/booking/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/booking/Operation.md) ; also used by: Operation: [BookingBlocksByIdPatch](BookingBlocksByIdPatch.md), [BookingBookingsByIdPatch](BookingBookingsByIdPatch.md), [BookingReservationsByIdPatch](BookingReservationsByIdPatch.md) ; needs: id <- [BookingGroupsGet](BookingGroupsGet.md), [BookingGroupsPost](BookingGroupsPost.md)
