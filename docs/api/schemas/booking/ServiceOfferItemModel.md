# booking/ServiceOfferItemModel
type: object | 5 ops

## Fields
- serviceDate (string(date), req) - The date this service is delivered
- amount ([AmountModel](AmountModel.md), req)
- isDefaultDate (boolean, req) - Depending on the postNextDay setting of the service it will by default be posted before or after midnight. Breakfast is usually delivered on the next morning, so all the dates from the day after arrival to the departure day are default dates and will have this flag set to true. Those are also the dates the service will be booked for if you do not specify dates in the book-service call. Still, you can override this and also book the dates set to IsDefaultDate = false.
- isMandatory (boolean, req) - Rate plans can have additional services. When booking an offer for such rate plans, those services are automatically booked. They are marked as mandatory and they cannot be removed.
- availableCount (integer(int32), null) - The number of services available.

Nested in: [ServiceOfferModel](ServiceOfferModel.md)
Reaches 5 operation(s) through nesting; run `tools/spec uses booking/ServiceOfferItemModel`
