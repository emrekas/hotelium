# rateplan/InvoiceNetworkIdentityModel
type: object | 3 ops

## Fields
- network (string, req) enum: Peppol - The Network through which to send the Invoice e. g. Peppol
- id (string, req) [len 1..] - The Id of the company at the network. e.g. "0208:123456789"

Nested in: [CompanyModel](CompanyModel.md), [CreateCompanyModel](CreateCompanyModel.md)
Reaches 3 operation(s) through nesting; run `tools/spec uses rateplan/InvoiceNetworkIdentityModel`
