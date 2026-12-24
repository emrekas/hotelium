# GET /v1/events
EventsGet | service: webhook | tag: Events | kind: read
Summary: Get the catalog of events that can be subscribed to
Auth: oauth2, any authenticated client (no scope required) | fine-grained permission: webhook.subscriptions.read

## Responses
200 -> array<[EventResponseModel](../../schemas/webhook/EventResponseModel.md)>
- topic (string, req) [len 1..] - The topic the event belongs to, e.g. "reservation"
- type (string, req) [len 1..] - The type of the event, e.g. "created"
- isGlobal (boolean, req) - True when the event's topic is global: a subscription that filters by property ids cannot include it
- description (string, null) - Description of the event, omitted when none is available
204 No events found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [EventResponseModel](../../schemas/webhook/EventResponseModel.md)
