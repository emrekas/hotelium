# finance/CreateTransitoryChargeModel
type: object | 1 op

## Fields
- name (string, req) [len 1..] - The name, article number, or other description of this item
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- receipt (string, null) - Receipt for this transaction
- groupId (string, null) - Identifier used for grouping related charges together
- serviceType (string, null) enum: Other|Accommodation|FoodAndBeverages|CityTax|SecondCityTax - The service type. This is not used by accounting, but can be entered and stored on the charge.
- quantity (integer(int32), null) - The count of services provided. Defaults to 1. NOTE: this field will become required 07.05.2020.
- businessDate (string(date), null) - The business date of the charge. Defaults to the current date. In some cases you might want to post the charges to the previous business date, this is only possible until 6 AM of the current day.

Example: {"amount":{"amount":23,"currency":"EUR"},"name":"Restaurant","receipt":"R23412"}

Used by (request): [FinanceFolio-actionsByFolioIdTransitory-chargesPost](../../ops/finance/FinanceFolio-actionsByFolioIdTransitory-chargesPost.md)
