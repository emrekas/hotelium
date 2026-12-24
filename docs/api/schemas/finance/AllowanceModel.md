# finance/AllowanceModel
type: object | 2 ops

## Fields
- id (string, req) - ID for allowances. This is unique within one folio.
- amount ([AmountModel](AmountModel.md), req)
- reason (string, req) [len 1..] - Reason why this allowance was posted
- serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages|CancellationFees|NoShow|CityTax|SecondCityTax|LocalTax|ConsumptionTax
- serviceDate (string(date), req)
- created (string(date-time), req) - Date of creation
- movedFrom ([EmbeddedFolioModel](EmbeddedFolioModel.md))
- movedTo ([EmbeddedFolioModel](EmbeddedFolioModel.md))
- movedReason (string, null) - A reason why move operation was performed
- sourceChargeId (string, null) - ID of a charge allowance posted for. `Null` if posted for folio
- subAccountId (string, null) - ID of the custom sub-account the allowance has been posted to

Nested in: [FolioItemModel](FolioItemModel.md), [FolioModel](FolioModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/AllowanceModel`
