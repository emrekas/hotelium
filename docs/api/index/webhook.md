# webhook (7 ops)
Back: [index.md](../index.md) | Op files: `../ops/webhook/<opId>.md` | Schemas: `../schemas/webhook/<Name>.md`
Line: `METHOD /path - summary [operationId] -> ResponseSchema | kind | req: params | body: Schema (?=optional)`

### Events
GET /v1/events - Get the catalog of events that can be subscribed to [EventsGet] -> EventResponseModel[] | R
### HealthCheck
POST /v1/pinger [PingerPost] -> 200 | W
### Subscriptions
GET /v1/subscriptions - Get all subscriptions created for the current account and client [SubscriptionsGet] -> SubscriptionResponseModel[] | R
POST /v1/subscriptions - Creates subscription [SubscriptionsPost] -> CreateSubscriptionResponseModel | W | body: CreateSubscriptionRequestModel
GET /v1/subscriptions/{id} [SubscriptionsByIdGet] -> SubscriptionResponseModel | R | req: id
PUT /v1/subscriptions/{id} - Updates subscription [SubscriptionsByIdPut] -> 200 | W | req: id | body: ReplaceSubscriptionModel
DELETE /v1/subscriptions/{id} - Deletes subscription. [SubscriptionsByIdDelete] -> 204 | D | req: id
