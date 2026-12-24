# PUT /v1/subscriptions/{id}
SubscriptionsByIdPut | service: webhook | tag: Subscriptions | kind: write
Summary: Updates subscription
Update a subscription by subscription id.
Auth: oauth2, any authenticated client (no scope required)

## Parameters
- id (path, string(uuid), req) - Subscription id

## Request body (required): [ReplaceSubscriptionModel](../../schemas/webhook/ReplaceSubscriptionModel.md)
- endpointUrl (string, req) [len 1..] - Endpoint to which notifications will be sent to
- topics (array<string>, null) enum: Reservation|Folio|Invoice|RatePlan|Group|Block|Unit|NightAudit|Fiscalization|Booking|Company|UnitGroup|Maintenance|Account|Property|CityTax|Service|UnitAttributeDefinition|PaymentTransaction|Schedule|Application - Subscribe to events from the provided topics
- events (array<string>, null) - Events for which you want to receive notifications
- propertyIds (array<string>, null) - List of Ids for the properties for which the subscription is configured If the list is empty then the webhooks will be delivered for all properties.

## Responses
200

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [ReplaceSubscriptionModel](../../schemas/webhook/ReplaceSubscriptionModel.md) ; needs: id <- [SubscriptionsGet](SubscriptionsGet.md), [SubscriptionsPost](SubscriptionsPost.md)
