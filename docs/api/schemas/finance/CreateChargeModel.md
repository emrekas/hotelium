# finance/CreateChargeModel
type: object | 1 op

## Fields
- serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages|CityTax|SecondCityTax - The service type, used by accounting to determine the correct revenue account
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The VAT type, used by accounting to determine the correct vat amount and account
- subAccountId (string, null) - ID of the custom sub-account to post the charge to, used by accounting to determine the correct revenue account
- name (string, req) [len 1..] - The name, article number, or other description of this charge
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- receipt (string, null) - Receipt for this transaction
- quantity (integer(int32), null) - The count of services provided. Defaults to 1. NOTE: this field will become required 07.05.2020.
- businessDate (string(date), null) - The business date of the charge. Defaults to the current date. In some cases you might want to post the charges to the previous business date, this is only possible until 6 AM of the current day.

Example: {"amount":{"amount":23,"currency":"EUR"},"name":"Restaurant","receipt":"R23412","serviceType":"FoodAndBeverages","subAccountId":"MUC-BEER","vatType":"Normal"}

Used by (request): [FinanceFolio-actionsByFolioIdChargesPost](../../ops/finance/FinanceFolio-actionsByFolioIdChargesPost.md)
