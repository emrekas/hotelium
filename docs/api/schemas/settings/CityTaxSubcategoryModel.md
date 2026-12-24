# settings/CityTaxSubcategoryModel
type: object | 2 ops

## Fields
- name (map<string,string>, req) - The name of the city tax subcategory
- value (number(double), req) - Fixed value of the tax for this age category
- age ([CityTaxSubcategoryAgeModel](CityTaxSubcategoryAgeModel.md), req)

Nested in: [CityTaxModel](CityTaxModel.md), [CreateCityTaxModel](CreateCityTaxModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses settings/CityTaxSubcategoryModel`
