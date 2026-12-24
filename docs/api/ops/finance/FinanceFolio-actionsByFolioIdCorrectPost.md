# POST /finance/v1/folio-actions/{folioId}/correct
FinanceFolio-actionsByFolioIdCorrectPost | service: finance | tag: FolioActions | kind: write
Summary: Corrects a folio by moving some charges. This operation creates a new folio with the charges from the request. The payment, equal to the sum of charges, is also split to this new folio so that both folios will have 0 balance.
Allowance value posted must not exceed sum of charges minus existing allowances
Auth: oauth2, any of scopes: folios.manage, admin | fine-grained permission: core.folios.correct

## Parameters
- folioId (path, string, req) - The folio ID
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CorrectFolioRequest](../../schemas/finance/CorrectFolioRequest.md)
- reason (string, req) [len 1..] - Description of why the correction is performed
- chargeIds (array<string>, null) - The IDs of the charges that should be moved
- allowanceIds (array<string>, null) - The IDs of the allowances that should be moved Only moving global allowances is supported
- transitoryChargeIds (array<string>, null) - The IDs of the transitory charges that should be moved

## Responses
201 Folio correction was successful. Correction folio created. -> [FolioCreatedModel](../../schemas/finance/FolioCreatedModel.md) [headers: Location]
- id (string, req) - The folio id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CorrectFolioRequest](../../schemas/finance/CorrectFolioRequest.md), [FolioCreatedModel](../../schemas/finance/FolioCreatedModel.md) ; also used by: FolioCreatedModel: [FinanceFoliosPost](FinanceFoliosPost.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
