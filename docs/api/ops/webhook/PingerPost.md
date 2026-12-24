# POST /v1/pinger
PingerPost | service: webhook | tag: HealthCheck | kind: write
Summary: (none)
Auth: oauth2, any authenticated client (no scope required)

## Parameters
- url (query, string, opt)

## Responses
200 OK

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: (none)
