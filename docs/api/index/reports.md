# reports (5 ops)
Back: [index.md](../index.md) | Op files: `../ops/reports/<opId>.md` | Schemas: `../schemas/reports/<Name>.md`
Line: `METHOD /path - summary [operationId] -> ResponseSchema | kind | req: params | body: Schema (?=optional)`

### Reports
GET /reports/v1/reports/arrivals - Returns the number of arrivals in a month for a property [ReportsReportsArrivalsGet] -> ArrivalsReportModel | R | req: propertyId,month,year
GET /reports/v1/reports/company-invoices-vat - Returns the list of company invoices with information on the company and the VAT breakdown [ReportsReportsCompany-invoices-vatGet] -> CompaniesVatReportListModel | R | req: propertyId
GET /reports/v1/reports/ordered-services - List of ordered services [ReportsReportsOrdered-servicesGet] -> OrderedServicesListModel | R | req: propertyId,serviceIds,from,to
GET /reports/v1/reports/property-performance - Returns the property performance report which includes the ADR and the RevPAR for each business day. [ReportsReportsProperty-performanceGet] -> PropertyPerformanceReportModel | R | req: propertyId,from,to
GET /reports/v1/reports/revenues - Returns the revenues report for a property [ReportsReportsRevenuesGet] -> RevenuesReportItemModel | R | req: propertyId,from,to
