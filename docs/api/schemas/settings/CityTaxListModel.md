# settings/CityTaxListModel
type: object | 1 op

## Fields
- cityTaxes (array<[CityTaxItemModel](CityTaxItemModel.md)>, req) - List of city taxes
- count (integer(int64), req) - Total count of items

Example: {"cityTaxes":[{"code":"TAX","description":"5 Euro per person per night","id":"BER-TAX","includeCityTaxInRateAmount":false,"name":"Bettensteuer","priority":1,"propertyId":"BER","taxHandlingType":"AfterTax","type":"PerPersonPerNight","value":1,"vatType":"Without"}],"count":1}

Used by (response): [SettingsCity-taxGet](../../ops/settings/SettingsCity-taxGet.md)
