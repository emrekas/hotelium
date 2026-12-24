# POST /finance/v1/folio-actions/{folioId}/bulk-allowances
FinanceFolio-actionsByFolioIdBulk-allowancesPost | service: finance | tag: FolioActions | kind: write
Summary: Posts allowances for a folio
Allowance value posted must not exceed sum of charges minus existing allowances
Auth: oauth2, any of scopes: allowances.post, folios.manage, admin | fine-grained permission: core.folios.post_charge_allowance

## Parameters
- folioId (path, string, req) - The ID of the folio.
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateAllowanceBulkModel](../../schemas/finance/CreateAllowanceBulkModel.md)
- items (array<[CreateAllowanceBulkItemModel](../../schemas/finance/CreateAllowanceBulkItemModel.md)>, req) - The list of actions to perform
  - chargeId (string, req) - The ID of the charge
  - amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
- reason (string, req) [len 1..400] - Description of why allowances are added
- businessDate (string(date), null) - The business date of the allowance. Defaults to the current date. In some cases you might want to post the allowances to the previous business date, this is only possible until 6 AM of the current day.

## Responses
200 Success. -> [BulkAllowanceCreatedModel](../../schemas/finance/BulkAllowanceCreatedModel.md)
- items (array<[BulkAllowanceCreatedItemModel](../../schemas/finance/BulkAllowanceCreatedItemModel.md)>, req) - Allowances that have been created
  - id (string, req) - The id of the created allowance
  - sourceChargeId (string, req) - The id of the charge the allowance has been added to
204 No Content

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [BulkAllowanceCreatedModel](../../schemas/finance/BulkAllowanceCreatedModel.md), [CreateAllowanceBulkModel](../../schemas/finance/CreateAllowanceBulkModel.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
