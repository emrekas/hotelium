# reports/CompanyModel
type: object | 1 op

## Fields
- id (string, req) - The ID of the company
- code (string, req) - The code for the company
- name (string, req) [len 1..] - The name of the company
- taxId (string, null) - The tax ID of the company
- address ([AddressModel](AddressModel.md), req)

Nested in: [CompaniesVatReportItemModel](CompaniesVatReportItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses reports/CompanyModel`
