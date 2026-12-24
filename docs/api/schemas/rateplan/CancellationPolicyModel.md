# rateplan/CancellationPolicyModel
type: object | 1 op

## Fields
- id (string, req) - The cancellation policy id
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the policy
- name (map<string,string>, req) - The name for the cancellation policy
- description (map<string,string>, req) - The description for the cancellation policy
- propertyId (string, req) - The id of the property where the cancellation policy was created
- periodFromReference ([PeriodModel](PeriodModel.md), req)
- reference (string, req) enum: PriorToArrival|AfterBooking - The due date for the cancellation policy will be calculated based on this reference point, and the defined time period. Examples: - 1 day and 12 hours prior to arrival - 0 prior to arrival (meaning, cancellations are always free) - 24 hours after booking - 0 after booking (meaning, cancellations ar never free)
- fee ([FeeDetailsModel](FeeDetailsModel.md), req)

Example: {"code":"FLE","description":{"de":"Kostenfreies Storno bis 36 Stunden vor Ankunft.","en":"Free cancellation until 36 hours before arrival."},"fee":{"percentValue":{"includeServiceIds":["MUC-BRK"],"limit":1,"percent":100},"vatType":"Reduced"},"id":"MUC-FLE","name":{"de":"Flexibel","en":"Flexible"},"periodFromReference":{"days":1,"hours":12},"propertyId":"MUC","reference":"PriorToArrival"}

Used by (response): [RateplanCancellation-policiesByIdGet](../../ops/rateplan/RateplanCancellation-policiesByIdGet.md)
