# settings/CapturePolicyListModel
type: object | 1 op

## Fields
- capturePolicies (array<[CapturePolicyItemModel](CapturePolicyItemModel.md)>, req) - List of capture policies
- count (integer(int64), req) - Total count of items

Example: {"capturePolicies":[{"captureCancellationFee":false,"captureNoShowFee":false,"capturePayment":"CheckOut","capturePrepayment":true,"code":"CAP","id":"MUC-CAP","postOtaBankTransferOnCheckOut":false,"propertyId":"MUC"}],"count":1}

Used by (response): [SettingsCapture-policiesGet](../../ops/settings/SettingsCapture-policiesGet.md)
