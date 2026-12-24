# POST /finance/v1/folio-actions/{folioId}/transitory-charges
FinanceFolio-actionsByFolioIdTransitory-chargesPost | service: finance | tag: FolioActions | kind: write
Summary: Adds and directly posts a transitory charge to the folio. If there are any fees configured for the property, an additional charge for each configured fee will be added.
Adds a transitory item for any good or service, and directly posts it. To be used for sales that are not revenue of the property,
but should appear on te guest's invoice.
Requires 'allowed action': AddCharge.
Auth: oauth2, any of scopes: charges.create, folios.manage, admin | fine-grained permission: core.folios.post_transitory_charge

## Parameters
- folioId (path, string, req) - The folio ID
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateTransitoryChargeModel](../../schemas/finance/CreateTransitoryChargeModel.md)
- name (string, req) [len 1..] - The name, article number, or other description of this item
- amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- receipt (string, null) - Receipt for this transaction
- groupId (string, null) - Identifier used for grouping related charges together
- serviceType (string, null) enum: Other|Accommodation|FoodAndBeverages|CityTax|SecondCityTax - The service type. This is not used by accounting, but can be entered and stored on the charge.
- quantity (integer(int32), null) - The count of services provided. Defaults to 1. NOTE: this field will become required 07.05.2020.
- businessDate (string(date), null) - The business date of the charge. Defaults to the current date. In some cases you might want to post the charges to the previous business date, this is only possible until 6 AM of the current day.

## Responses
200 Success. -> [CreatedSubResourceIdModel](../../schemas/finance/CreatedSubResourceIdModel.md)
- id (string, req)

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateTransitoryChargeModel](../../schemas/finance/CreateTransitoryChargeModel.md), [CreatedSubResourceIdModel](../../schemas/finance/CreatedSubResourceIdModel.md) ; also used by: CreatedSubResourceIdModel: [FinanceFolio-actionsByFolioIdAllowancesPost](FinanceFolio-actionsByFolioIdAllowancesPost.md), [FinanceFolio-actionsByFolioIdChargesByChargeIdAllowancesPost](FinanceFolio-actionsByFolioIdChargesByChargeIdAllowancesPost.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
