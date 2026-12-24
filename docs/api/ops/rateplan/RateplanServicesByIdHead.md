# HEAD /rateplan/v1/services/{id}
RateplanServicesByIdHead | service: rateplan | tag: Service | kind: read
Summary: Check if a service exists
Check if a service exists by id.
Auth: oauth2, any of scopes: services.read, setup.read, setup.manage, admin | fine-grained permission: core.services.read

## Parameters
- id (path, string, req) - The id of the service.

## Responses
200 The service exists.

## Errors
standard: 400 401 403 404 499 500 503 (see ../../errors.md)

Related: needs: id <- [RateplanServicesGet](RateplanServicesGet.md), [RateplanServicesPost](RateplanServicesPost.md)
