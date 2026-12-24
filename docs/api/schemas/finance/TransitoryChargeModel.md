# finance/TransitoryChargeModel
type: object | 2 ops

## Fields
- id (string, req) - ID for transitory charge. This is unique within one folio.
- name (string, req) [len 1..] - The name, article number, or other description of this item
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- serviceType (string, null) enum: Other|Accommodation|FoodAndBeverages|CancellationFees|NoShow|CityTax|SecondCityTax|LocalTax|ConsumptionTax - The service type of this transitory charge. As revenue and VAT of transitory charges are not recorded for the hotel, this is just FYI.
- serviceDate (string(date), req) - The date when this charge was added.
- created (string(date-time), req) - Date of creation
- receipt (string, null) - Receipt for this transaction
- movedFrom ([EmbeddedFolioModel](EmbeddedFolioModel.md))
- movedTo ([EmbeddedFolioModel](EmbeddedFolioModel.md))
- movedReason (string, null) - A reason why move operation was performed
- quantity (integer(int32), req) - The count of services provided

Nested in: [FolioItemModel](FolioItemModel.md), [FolioModel](FolioModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/TransitoryChargeModel`
