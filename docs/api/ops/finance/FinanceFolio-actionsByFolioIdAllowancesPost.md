# POST /finance/v1/folio-actions/{folioId}/allowances
FinanceFolio-actionsByFolioIdAllowancesPost | service: finance | tag: FolioActions | kind: write
Summary: Posts an allowance for a folio
Allowance value posted must not exceed sum of charges minus existing allowances
Auth: oauth2, any of scopes: allowances.post, folios.manage, admin | fine-grained permission: core.folios.post_folio_allowance

## Parameters
- folioId (path, string, req) - The folio ID
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateAllowanceForFolioModel](../../schemas/finance/CreateAllowanceForFolioModel.md)
- serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages|CityTax|SecondCityTax - The service type, used by accounting to determine the correct revenue account
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The VAT type, used by accounting to determine the correct vat amount and account
- subAccountId (string, null) - ID of the custom sub-account to post the allowance to, used by accounting to determine the correct revenue account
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

Related: schemas: [CreateAllowanceForFolioModel](../../schemas/finance/CreateAllowanceForFolioModel.md), [CreatedSubResourceIdModel](../../schemas/finance/CreatedSubResourceIdModel.md) ; also used by: CreatedSubResourceIdModel: [FinanceFolio-actionsByFolioIdChargesByChargeIdAllowancesPost](FinanceFolio-actionsByFolioIdChargesByChargeIdAllowancesPost.md), [FinanceFolio-actionsByFolioIdTransitory-chargesPost](FinanceFolio-actionsByFolioIdTransitory-chargesPost.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
