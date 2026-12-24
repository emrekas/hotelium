# finance/FolioDebitorModel
type: object | 3 ops

## Fields
- type (string, null) enum: Booker|PrimaryGuest|Company|AdditionalGuest|Property - Whether the debitor is the booker, the primary guest, an additional guest, or the company. When the folio has a company, the only possible value is 'Company'. 'Property' is a reserved type for the house folio.
- title (string, null) enum: Mr|Ms|Dr|Prof|Mrs|Other - Title
- firstName (string, null) - First name
- name (string, null) - Last name
- address ([NonStrictAddressModel](NonStrictAddressModel.md))
- company ([CompanyInfoModel](CompanyInfoModel.md))
- personalTaxId (string, null) - Debitor's Tax Id if debitor is a person
- reference (string, null) [len ..400] - Any additional information about the debitor that should be present on the invoice
- email (string, null) - Debitor's email
- phone (string, null) - Debitor's phone

Nested in: [CreateFolioModel](CreateFolioModel.md), [FolioItemModel](FolioItemModel.md), [FolioModel](FolioModel.md)
Reaches 3 operation(s) through nesting; run `tools/spec uses finance/FolioDebitorModel`
