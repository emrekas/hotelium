# DELETE /rateplan/v1/services/{id}
RateplanServicesByIdDelete | service: rateplan | tag: Service | kind: destructive
Summary: Delete a service
Use this call to delete a service.
Auth: oauth2, any of scopes: services.create, setup.manage, admin | fine-grained permission: core.services.delete

## Parameters
- id (path, string, req) - The id of the service.

## Responses
204 Deletion of the service was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [RateplanServicesGet](RateplanServicesGet.md), [RateplanServicesPost](RateplanServicesPost.md)
