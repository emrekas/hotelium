# finance/ChargeModel
type: object | 2 ops

## Fields
- id (string, req) - ID for charges. This is unique within one folio.
- serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages|CancellationFees|NoShow|CityTax|SecondCityTax|LocalTax|ConsumptionTax - The type of the service or good
- name (string, req) [len 1..] - The name, article number, or other description of this charge
- translatedNames (map<string,string>, null) - The name, article number, or other description of this charge translated in different languages
- isPosted (boolean, req) - Status: is this already posted?
- serviceDate (string(date), req) - The day when the line item is (or was) due to be charged.
- created (string(date-time), req) - Date of creation
- movedFrom ([EmbeddedFolioModel](EmbeddedFolioModel.md))
- movedTo ([EmbeddedFolioModel](EmbeddedFolioModel.md))
- movedReason (string, null) - A reason why move operation was performed
- routedFrom ([EmbeddedFolioModel](EmbeddedFolioModel.md))
- routedTo ([EmbeddedFolioModel](EmbeddedFolioModel.md))
- amount ([AmountModel](AmountModel.md), req)
- receipt (string, null) - Receipt for this transaction
- groupId (string, null) - Identifier used for grouping related charges together
- subAccountId (string, null) - ID of the custom sub-account the charge has been posted to
- quantity (integer(int32), req) - The count of services provided
- type (string, req) enum: Direct|TimeSlice|IncludedService|ExtraService|CityTax|NoShowFee|CancellationFee|ServiceFee|Tax|SecondCityTax|GuestLevy - The type of the charge

Nested in: [FolioItemModel](FolioItemModel.md), [FolioModel](FolioModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/ChargeModel`
