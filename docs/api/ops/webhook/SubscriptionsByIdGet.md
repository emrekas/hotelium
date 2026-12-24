# GET /v1/subscriptions/{id}
SubscriptionsByIdGet | service: webhook | tag: Subscriptions | kind: read
Summary: (none)
Auth: oauth2, any authenticated client (no scope required) | fine-grained permission: webhook.subscriptions.read

## Parameters
- id (path, string(uuid), req)

## Responses
200 OK -> [SubscriptionResponseModel](../../schemas/webhook/SubscriptionResponseModel.md)
- id (string(uuid), req)
- topics (array<string>, null) enum: Reservation|Folio|Invoice|RatePlan|Group|Block|Unit|NightAudit|Fiscalization|Booking|Company|UnitGroup|Maintenance|Account|Property|CityTax|Service|UnitAttributeDefinition|PaymentTransaction|Schedule|Application
- events (array<string>, null)
- endpointUrl (string(uri), req)
- created (string(date-time), req)
- propertyIds (array<string>, null)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [SubscriptionResponseModel](../../schemas/webhook/SubscriptionResponseModel.md) ; also used by: SubscriptionResponseModel: [SubscriptionsGet](SubscriptionsGet.md) ; needs: id <- [SubscriptionsGet](SubscriptionsGet.md), [SubscriptionsPost](SubscriptionsPost.md)
