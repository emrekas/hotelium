# GET /settings/v1/features/{propertyId}
SettingsFeaturesByPropertyIdGet | service: settings | tag: FeatureSettings | kind: read
Summary: Get feature settings for a property.
Get feature settings for a property.
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.features.read

## Parameters
- propertyId (path, string, req) - The ID of the property.

## Responses
200 Returns feature settings. -> [FeatureSettingsModel](../../schemas/settings/FeatureSettingsModel.md)
- areCustomRevenueSubAccountsEnabled (boolean, req) - Are custom sub-accounts for revenue enabled.
- performAccountingForOpenInvoiceActions (boolean, req) - Whether marking an AR invoice as written off/paid leads to accounting or not.
- showRecipientForEachLineItemOnTheInvoice (boolean, req) - Whether to display the main guest's name for each charge on the invoice if the invoice contains charges from several reservations.
- maxAmountForMinimalInvoices (number(double), null) - If the amount for the invoice is lower than this value, allow creating invoices with the name only.
- invoiceNumberPattern (string, req) [len 1..] - Pattern to generate the invoice number. Consists of three parts: custom prefix (optional), date template (optional), and number template (required). use '0' for numbers; 'd' or 'dd' for days; 'M' or 'MM' for months; 'yy' or 'yyyy' for years. To set a custom prefix, enclose it in quotation marks ("). Allowed symbols in the prefix: digits, uppercase letters, .,_,-. Example: pattern "MUC-"yyyy0000 will produce invoice numbers like MUC-20190001.
- advanceInvoiceNumberPattern (string, req) [len 1..] - Pattern to generate the advance invoice number. Consists of three parts: custom prefix (optional), date template (optional), and number template (required). use '0' for numbers; 'd' or 'dd' for days; 'M' or 'MM' for months; 'yy' or 'yyyy' for years. To set a custom prefix, enclose it in quotation marks ("). Allowed symbols in the prefix: digits, uppercase letters, .,_,-. Example: pattern "MUC-"yyyy0000 will produce invoice numbers like MUC-20190001.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [FeatureSettingsModel](../../schemas/settings/FeatureSettingsModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
