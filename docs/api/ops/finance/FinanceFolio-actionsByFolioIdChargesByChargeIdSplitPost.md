# POST /finance/v1/folio-actions/{folioId}/charges/{chargeId}/split
FinanceFolio-actionsByFolioIdChargesByChargeIdSplitPost | service: finance | tag: FolioActions | kind: write
Summary: Splits a charge into two using the percent or amount provided Creates an allowance and two new charges.
Auth: oauth2, any of scopes: allowances.post, charges.create, folios.manage, admin | fine-grained permission: core.folios.split_charge

## Parameters
- folioId (path, string, req) - The folio ID
- chargeId (path, string, req) - The ID of the charge
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [SplitChargeRequest](../../schemas/finance/SplitChargeRequest.md)
- percent (number(double), null) - The percent to split charge (between 0 and 100)
- amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md))
  - amount (number(double), req)
  - currency (string, req)
- type (string, req) enum: ByPercent|ByAmount - How to split the charge: by percent value, or by absolute amount

## Responses
200 OK -> [SplitChargeResult](../../schemas/finance/SplitChargeResult.md)
- allowanceId (string, req)
- firstChargeId (string, req)
- secondChargeId (string, req)
204 No Content

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [SplitChargeRequest](../../schemas/finance/SplitChargeRequest.md), [SplitChargeResult](../../schemas/finance/SplitChargeResult.md) ; needs: chargeId <- [FinanceFoliosByIdGet](FinanceFoliosByIdGet.md), [FinanceFoliosGet](FinanceFoliosGet.md); folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
