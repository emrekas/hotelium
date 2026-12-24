# finance/CreateFolioModel
type: object | 1 op

## Fields
- reservationId (string, null) - The ID of the reservation for which a guest folio should be created
- companyId (string, null) - The ID of the company for which a folio should be created
- debitor ([FolioDebitorModel](FolioDebitorModel.md), req)
- type (string, null) enum: Guest|External - The type of the folio to create. Default is the guest folio. This field will become required 01.11.2019.
- propertyId (string, null) - The ID of the property for which an external folio should be created.
- code (string, null) - Optional code for external folios. If present, the id of the folio will be propertyId-code (MUC-SOMETHING); If no code is provided, the id of the folio will be propertyId-ext-number (MUC-EXT-282).

Used by (request): [FinanceFoliosPost](../../ops/finance/FinanceFoliosPost.md)
