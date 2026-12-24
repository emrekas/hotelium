# GET /booking/v1/types/sources
BookingTypesSourcesGet | service: booking | tag: Types | kind: read
Summary: Returns a list of supported sources.
Returns a list of channels that could be used as a source to create bookings.
Auth: none declared | fine-grained permission: core.booking_types.read

## Responses
200 Success. -> [SourceListModel](../../schemas/booking/SourceListModel.md)
- sources (array<string>, req) - List of sources.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [SourceListModel](../../schemas/booking/SourceListModel.md)
