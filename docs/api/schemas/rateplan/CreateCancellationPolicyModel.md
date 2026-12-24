# rateplan/CreateCancellationPolicyModel
type: object | 1 op

## Fields
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the cancellation policy, used to assemble its id
- name (map<string,string>, req) - The name for the cancellation policy
- description (map<string,string>, req) - The description for the cancellation policy
- propertyId (string, req) - The id of the property where the cancellation policy will be created
- periodFromReference ([PeriodModel](PeriodModel.md))
- reference (string, req) enum: PriorToArrival|AfterBooking - The due date for the cancellation policy will be calculated based on this reference point
- fee ([FeeDetailsModel](FeeDetailsModel.md), req)

Example: {"code":"FLE","description":{"de":"Kostenfreies Storno bis 36 Stunden vor Ankunft.","en":"Free cancellation until 36 hours before arrival."},"fee":{"percentValue":{"includeServiceIds":["MUC-BRK"],"limit":1,"percent":100},"vatType":"Reduced"},"name":{"de":"Flexibel","en":"Flexible"},"periodFromReference":{"days":1,"hours":12},"propertyId":"MUC","reference":"PriorToArrival"}

Used by (request): [RateplanCancellation-policiesPost](../../ops/rateplan/RateplanCancellation-policiesPost.md)
