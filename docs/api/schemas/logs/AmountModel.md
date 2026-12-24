# logs/AmountModel
type: object | 1 op

## Fields
- grossAmount (number(double), req)
- netAmount (number(double), req)
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed
- vatPercent (number(double), req)
- currency (string, req)

Example: {"currency":"USD","grossAmount":107,"netAmount":100,"vatPercent":7,"vatType":"Reduced"}

Nested in: [ReservationServiceChangeModel](ReservationServiceChangeModel.md), [ReservationTimeSliceChangeModel](ReservationTimeSliceChangeModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses logs/AmountModel`
