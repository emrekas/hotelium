# booking/ServiceModel
type: object | 10 ops

## Fields
- id (string, req) - The service id
- code (string, req) - The code for the service
- name (string, req) [len 1..] - The name for the service
- description (string, req) [len 1..] - The description for the service
- pricingUnit (string, req) enum: Room|Person - Defines the granularity (room, person) for which this item is offered and priced
- defaultGrossPrice ([MonetaryValueModel](MonetaryValueModel.md), req)

Nested in: [ReservationServiceItemModel](ReservationServiceItemModel.md), [ServiceOfferModel](ServiceOfferModel.md)
Reaches 10 operation(s) through nesting; run `tools/spec uses booking/ServiceModel`
