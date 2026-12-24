# finance/CreateRoutingModel
type: object | 1 op
With this request you can create a routing

## Fields
- bookingId (string, req) - The ID of the booking
- propertyId (string, req) - The ID of the property
- filter ([CreateRoutingFilterModel](CreateRoutingFilterModel.md))
- destinationFolioId (string, req) - The ID of the destination folio

Example: {"bookingId":"XPGMSXGF","destinationFolioId":"XPGMSXGF-2-1","filter":{"folioIds":["XPGMSXGF-1-1"],"serviceIds":["MUC-BRK"],"serviceTypes":["Accommodation","FoodAndBeverages"],"subAccountIds":["MUC-REST"]},"propertyId":"MUC"}

Used by (request): [FinanceRoutingsPost](../../ops/finance/FinanceRoutingsPost.md)
