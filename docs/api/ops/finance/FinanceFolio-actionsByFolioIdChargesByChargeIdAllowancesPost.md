# POST /finance/v1/folio-actions/{folioId}/charges/{chargeId}/allowances
FinanceFolio-actionsByFolioIdChargesByChargeIdAllowancesPost | service: finance | tag: FolioActions | kind: write
Summary: Posts an allowance for a charge
Allowance value posted must not exceed source charge minus allowances posted for this charge
Auth: oauth2, any of scopes: allowances.post, folios.manage, admin | fine-grained permission: core.folios.post_charge_allowance

## Parameters
- folioId (path, string, req) - The folio ID
- chargeId (path, string, req) - The ID of the charge allowance posted for
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateAllowanceForChargeModel](../../schemas/finance/CreateAllowanceForChargeModel.md)
- reason (string, req) [len 1..400] - Reason why this allowance is posted
- amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- businessDate (string(date), null) - The business date of the allowance. Defaults to the current date. In some cases you might want to post the allowances to the previous business date, this is only possible until 6 AM of the current day.

## Responses
200 Success. -> [CreatedSubResourceIdModel](../../schemas/finance/CreatedSubResourceIdModel.md)
- id (string, req)

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateAllowanceForChargeModel](../../schemas/finance/CreateAllowanceForChargeModel.md), [CreatedSubResourceIdModel](../../schemas/finance/CreatedSubResourceIdModel.md) ; also used by: CreatedSubResourceIdModel: [FinanceFolio-actionsByFolioIdAllowancesPost](FinanceFolio-actionsByFolioIdAllowancesPost.md), [FinanceFolio-actionsByFolioIdTransitory-chargesPost](FinanceFolio-actionsByFolioIdTransitory-chargesPost.md) ; needs: chargeId <- [FinanceFoliosByIdGet](FinanceFoliosByIdGet.md), [FinanceFoliosGet](FinanceFoliosGet.md); folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
