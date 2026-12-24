# POST /finance/v1/folios
FinanceFoliosPost | service: finance | tag: Folio | kind: write
Summary: Create additional folios for a reservation, or new external folios
Use this call to create a new folio.
Auth: oauth2, any of scopes: reservations.create, reservations.manage, folios.manage, admin | fine-grained permission: core.folios.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateFolioModel](../../schemas/finance/CreateFolioModel.md)
- reservationId (string, null) - The ID of the reservation for which a guest folio should be created
- companyId (string, null) - The ID of the company for which a folio should be created
- debitor ([FolioDebitorModel](../../schemas/finance/FolioDebitorModel.md), req)
  - type (string, null) enum: Booker|PrimaryGuest|Company|AdditionalGuest|Property - Whether the debitor is the booker, the primary guest, an additional guest, or the company. When the folio has a company, the only possible value is 'Company'. 'Property' is a reserved type for the house folio.
  - title (string, null) enum: Mr|Ms|Dr|Prof|Mrs|Other - Title
  - firstName (string, null) - First name
  - name (string, null) - Last name
  - address ([NonStrictAddressModel](../../schemas/finance/NonStrictAddressModel.md))
  - company ([CompanyInfoModel](../../schemas/finance/CompanyInfoModel.md))
  - personalTaxId (string, null) - Debitor's Tax Id if debitor is a person
  - reference (string, null) [len ..400] - Any additional information about the debitor that should be present on the invoice
  - email (string, null) - Debitor's email
  - phone (string, null) - Debitor's phone
- type (string, null) enum: Guest|External - The type of the folio to create. Default is the guest folio. This field will become required 01.11.2019.
- propertyId (string, null) - The ID of the property for which an external folio should be created.
- code (string, null) - Optional code for external folios. If present, the id of the folio will be propertyId-code (MUC-SOMETHING); If no code is provided, the id of the folio will be propertyId-ext-number (MUC-EXT-282).

## Responses
201 Success -> [FolioCreatedModel](../../schemas/finance/FolioCreatedModel.md) [headers: Location]
- id (string, req) - The folio id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateFolioModel](../../schemas/finance/CreateFolioModel.md), [FolioCreatedModel](../../schemas/finance/FolioCreatedModel.md) ; also used by: FolioCreatedModel: [FinanceFolio-actionsByFolioIdCorrectPost](FinanceFolio-actionsByFolioIdCorrectPost.md) ; feeds: [FinanceExternal-accountsGet](FinanceExternal-accountsGet.md), [FinanceFolio-actionsByFolioIdAllowancesPost](FinanceFolio-actionsByFolioIdAllowancesPost.md), [FinanceFolio-actionsByFolioIdBulk-allowancesPost](FinanceFolio-actionsByFolioIdBulk-allowancesPost.md), [FinanceFolio-actionsByFolioIdCancellation-feePost](FinanceFolio-actionsByFolioIdCancellation-feePost.md), [FinanceFolio-actionsByFolioIdChargesByChargeIdAllowancesPost](FinanceFolio-actionsByFolioIdChargesByChargeIdAllowancesPost.md), [FinanceFolio-actionsByFolioIdChargesByChargeIdSplitPost](FinanceFolio-actionsByFolioIdChargesByChargeIdSplitPost.md), +30 more
