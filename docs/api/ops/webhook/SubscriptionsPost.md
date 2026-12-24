# POST /v1/subscriptions
SubscriptionsPost | service: webhook | tag: Subscriptions | kind: write
Summary: Creates subscription
Creating webhook subscriptions through swagger is disabled.
In order to create a subscription you must do it directly from your application.
To learn more visit: https://apaleo.dev/guides/start/webhook/
After creating the subscription, apaleo sends a ping to the endpoint.
If the response is not OK, the subscription will not be enabled and error returned
Auth: oauth2, any authenticated client (no scope required)

## Request body (required): [CreateSubscriptionRequestModel](../../schemas/webhook/CreateSubscriptionRequestModel.md)
- endpointUrl (string, req) [len 1..] - Endpoint to which notifications will be sent to
- topics (array<string>, null) enum: Reservation|Folio|Invoice|RatePlan|Group|Block|Unit|NightAudit|Fiscalization|Booking|Company|UnitGroup|Maintenance|Account|Property|CityTax|Service|UnitAttributeDefinition|PaymentTransaction|Schedule|Application - Subscribe to events from the provided topics
- events (array<string>, null) - Events for which you want to receive notifications
- propertyIds (array<string>, null) - List of Ids for the properties for which the subscription is configured If the list is empty then the webhooks will be delivered for all properties.

## Responses
201 Created -> [CreateSubscriptionResponseModel](../../schemas/webhook/CreateSubscriptionResponseModel.md)
- id (string(uuid))

## Errors
standard: 400 401 403 404 415 499 500 503 (see ../../errors.md)
custom: 422 Unprocessable Content -> [ErrorResponseModel](../../schemas/webhook/ErrorResponseModel.md)

Related: schemas: [CreateSubscriptionRequestModel](../../schemas/webhook/CreateSubscriptionRequestModel.md), [CreateSubscriptionResponseModel](../../schemas/webhook/CreateSubscriptionResponseModel.md) ; feeds: [SubscriptionsByIdDelete](SubscriptionsByIdDelete.md), [SubscriptionsByIdGet](SubscriptionsByIdGet.md), [SubscriptionsByIdPut](SubscriptionsByIdPut.md)
