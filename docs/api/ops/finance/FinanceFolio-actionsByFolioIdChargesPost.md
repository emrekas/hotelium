# POST /finance/v1/folio-actions/{folioId}/charges
FinanceFolio-actionsByFolioIdChargesPost | service: finance | tag: FolioActions | kind: write
Summary: Adds and directly posts a charge to the folio. If there are any fees configured for the property, an additional charge for each configured fee will be added.
Adds a charge for any good or service, and directly posts it. Can be used to charge items that are not part of the reservation,
but should appear on the invoice.
Requires 'allowed action': AddCharge.
Auth: oauth2, any of scopes: charges.create, folios.manage, admin | fine-grained permission: core.folios.post_charge

## Parameters
- folioId (path, string, req) - The folio ID
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateChargeModel](../../schemas/finance/CreateChargeModel.md)
- serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages|CityTax|SecondCityTax - The service type, used by accounting to determine the correct revenue account
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The VAT type, used by accounting to determine the correct vat amount and account
- subAccountId (string, null) - ID of the custom sub-account to post the charge to, used by accounting to determine the correct revenue account
- name (string, req) [len 1..] - The name, article number, or other description of this charge
- amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- receipt (string, null) - Receipt for this transaction
- quantity (integer(int32), null) - The count of services provided. Defaults to 1. NOTE: this field will become required 07.05.2020.
- businessDate (string(date), null) - The business date of the charge. Defaults to the current date. In some cases you might want to post the charges to the previous business date, this is only possible until 6 AM of the current day.

## Responses
200 Success. -> [AddedChargeModel](../../schemas/finance/AddedChargeModel.md)
- id (string, req) - The id of the added charge
- feeChargeIds (array<string>, null) - The fee charges ids

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [AddedChargeModel](../../schemas/finance/AddedChargeModel.md), [CreateChargeModel](../../schemas/finance/CreateChargeModel.md) ; also used by: AddedChargeModel: [FinanceFolio-actionsByFolioIdCancellation-feePost](FinanceFolio-actionsByFolioIdCancellation-feePost.md), [FinanceFolio-actionsByFolioIdNo-show-feePost](FinanceFolio-actionsByFolioIdNo-show-feePost.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
