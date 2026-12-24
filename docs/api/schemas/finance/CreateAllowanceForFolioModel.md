# finance/CreateAllowanceForFolioModel
type: object | 1 op

## Fields
- serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages|CityTax|SecondCityTax - The service type, used by accounting to determine the correct revenue account
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The VAT type, used by accounting to determine the correct vat amount and account
- subAccountId (string, null) - ID of the custom sub-account to post the allowance to, used by accounting to determine the correct revenue account
- reason (string, req) [len 1..400] - Reason why this allowance is posted
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- businessDate (string(date), null) - The business date of the allowance. Defaults to the current date. In some cases you might want to post the allowances to the previous business date, this is only possible until 6 AM of the current day.

Example: {"amount":{"amount":22,"currency":"EUR"},"reason":"Good guy discount","serviceType":"Other","subAccountId":"MUC-REST","vatType":"Normal"}

Used by (request): [FinanceFolio-actionsByFolioIdAllowancesPost](../../ops/finance/FinanceFolio-actionsByFolioIdAllowancesPost.md)
