# HEAD /booking/v1/groups/{id}
BookingGroupsByIdHead | service: booking | tag: Group | kind: read
Summary: Check if a certain group booking exists
Check if a group booking exists by id
Auth: oauth2, any of scopes: groups.read, reservations.read, reservations.manage, admin | fine-grained permission: core.groups.read

## Parameters
- id (path, string, req) - Id of the group booking to be checked for existence.

## Responses
200 The group booking exists.

## Errors
standard: 400 401 403 404 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingGroupsGet](BookingGroupsGet.md), [BookingGroupsPost](BookingGroupsPost.md)
