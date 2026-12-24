# webhook/EventResponseModel
type: object | 1 op

## Fields
- topic (string, req) [len 1..] - The topic the event belongs to, e.g. "reservation"
- type (string, req) [len 1..] - The type of the event, e.g. "created"
- isGlobal (boolean, req) - True when the event's topic is global: a subscription that filters by property ids cannot include it
- description (string, null) - Description of the event, omitted when none is available

Used by (response): [EventsGet](../../ops/webhook/EventsGet.md)
