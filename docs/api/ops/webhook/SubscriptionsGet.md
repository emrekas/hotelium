# GET /v1/subscriptions
SubscriptionsGet | service: webhook | tag: Subscriptions | kind: read
Summary: Get all subscriptions created for the current account and client
Auth: oauth2, any authenticated client (no scope required) | fine-grained permission: webhook.subscriptions.read

## Responses
200 -> array<[SubscriptionResponseModel](../../schemas/webhook/SubscriptionResponseModel.md)>
- id (string(uuid), req)
- topics (array<string>, null) enum: Reservation|Folio|Invoice|RatePlan|Group|Block|Unit|NightAudit|Fiscalization|Booking|Company|UnitGroup|Maintenance|Account|Property|CityTax|Service|UnitAttributeDefinition|PaymentTransaction|Schedule|Application
- events (array<string>, null)
- endpointUrl (string(uri), req)
- created (string(date-time), req)
- propertyIds (array<string>, null)
204 No subscriptions found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [SubscriptionResponseModel](../../schemas/webhook/SubscriptionResponseModel.md) ; also used by: SubscriptionResponseModel: [SubscriptionsByIdGet](SubscriptionsByIdGet.md) ; feeds: [SubscriptionsByIdDelete](SubscriptionsByIdDelete.md), [SubscriptionsByIdGet](SubscriptionsByIdGet.md), [SubscriptionsByIdPut](SubscriptionsByIdPut.md)
