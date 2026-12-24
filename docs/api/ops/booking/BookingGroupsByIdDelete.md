# DELETE /booking/v1/groups/{id}
BookingGroupsByIdDelete | service: booking | tag: Group | kind: destructive
Summary: Delete a certain group booking
Use this call to delete a group booking. This is only possible as long as no blocks exist that are linked to
this group booking
Auth: oauth2, any of scopes: groups.manage, reservations.manage, admin | fine-grained permission: core.groups.delete

## Parameters
- id (path, string, req) - Id of the group booking to be deleted.

## Responses
204 Deletion of the group was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingGroupsGet](BookingGroupsGet.md), [BookingGroupsPost](BookingGroupsPost.md)
