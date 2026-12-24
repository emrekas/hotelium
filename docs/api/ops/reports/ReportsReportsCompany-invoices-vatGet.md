# GET /reports/v1/reports/company-invoices-vat
ReportsReportsCompany-invoices-vatGet | service: reports | tag: Reports | kind: read
Summary: Returns the list of company invoices with information on the company and the VAT breakdown
Auth: oauth2, any of scopes: reports.read, admin | fine-grained permission: core.company_invoices_vat_reports.read

## Parameters
- propertyId (query, string, req) - Property ID
- companyIds (query, array<string>, opt) - Company IDs the report should be generated for
- dateFilter (query, array<string>, opt) - Set a date interval to get the report for. Cannot be more than 1 month. You can provide an array of string expressions which all need to apply. Each expression has the form of 'OPERATION_VALUE' where VALUE needs to be of the valid format of the property type and OPERATION can be: 'eq' for equals 'neq' for not equals 'lt' for less than 'gt' for greater than 'lte' for less than or equals 'gte' for greater than or equals For instance 'eq_5' would mean the value should equal 5 'lte_7' would mean the value should be less than or equal to 7

## Responses
200 -> [CompaniesVatReportListModel](../../schemas/reports/CompaniesVatReportListModel.md)
- companyInvoices (array<[CompaniesVatReportItemModel](../../schemas/reports/CompaniesVatReportItemModel.md)>, req) - List of company invoices
  - company ([CompanyModel](../../schemas/reports/CompanyModel.md), req)
  - invoice ([InvoiceModel](../../schemas/reports/InvoiceModel.md), req)
- count (integer(int64), req) - Total count of items
204 No Content

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CompaniesVatReportListModel](../../schemas/reports/CompaniesVatReportListModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
