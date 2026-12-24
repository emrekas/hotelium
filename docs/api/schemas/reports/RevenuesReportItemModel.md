# reports/RevenuesReportItemModel
type: object | 1 op

## Fields
- account ([ExportAccountModel](ExportAccountModel.md), req)
- netAmount ([MonetaryValueModel](MonetaryValueModel.md), req)
- grossAmount ([MonetaryValueModel](MonetaryValueModel.md), req)
- children (array<[RevenuesReportItemModel](RevenuesReportItemModel.md)>, null) - Child accounts of this account (circular)

Used by (response): [ReportsReportsRevenuesGet](../../ops/reports/ReportsReportsRevenuesGet.md)
