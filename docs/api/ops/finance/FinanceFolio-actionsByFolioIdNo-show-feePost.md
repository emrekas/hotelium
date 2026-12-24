# POST /finance/v1/folio-actions/{folioId}/no-show-fee
FinanceFolio-actionsByFolioIdNo-show-feePost | service: finance | tag: FolioActions | kind: write
Summary: Adds and directly posts a no-show fee to the folio. If there are any fees configured for the property, an additional charge for each configured fee will be added. If a routing instruction is defined for the no-show fee service type, the fee will be moved to the destination folio.
Adds a no-show fee, and directly posts it. No-show fees can only be posted on guest folios.
Requires 'allowed action': AddNoShowFee.
Auth: oauth2, any of scopes: charges.create, folios.manage, admin | fine-grained permission: core.folios.post_no_show_fee

## Parameters
- folioId (path, string, req) - The folio ID
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md)
- amount (number(double), req)
- currency (string, req)

## Responses
200 Success. -> [AddedChargeModel](../../schemas/finance/AddedChargeModel.md)
- id (string, req) - The id of the added charge
- feeChargeIds (array<string>, null) - The fee charges ids

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [AddedChargeModel](../../schemas/finance/AddedChargeModel.md), [MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md) ; also used by: AddedChargeModel: [FinanceFolio-actionsByFolioIdCancellation-feePost](FinanceFolio-actionsByFolioIdCancellation-feePost.md), [FinanceFolio-actionsByFolioIdChargesPost](FinanceFolio-actionsByFolioIdChargesPost.md) | MonetaryValueModel: [FinanceFolio-actionsByFolioIdCancellation-feePost](FinanceFolio-actionsByFolioIdCancellation-feePost.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
