# settings/FeatureSettingsModel
type: object | 1 op

## Fields
- areCustomRevenueSubAccountsEnabled (boolean, req) - Are custom sub-accounts for revenue enabled.
- performAccountingForOpenInvoiceActions (boolean, req) - Whether marking an AR invoice as written off/paid leads to accounting or not.
- showRecipientForEachLineItemOnTheInvoice (boolean, req) - Whether to display the main guest's name for each charge on the invoice if the invoice contains charges from several reservations.
- maxAmountForMinimalInvoices (number(double), null) - If the amount for the invoice is lower than this value, allow creating invoices with the name only.
- invoiceNumberPattern (string, req) [len 1..] - Pattern to generate the invoice number. Consists of three parts: custom prefix (optional), date template (optional), and number template (required). use '0' for numbers; 'd' or 'dd' for days; 'M' or 'MM' for months; 'yy' or 'yyyy' for years. To set a custom prefix, enclose it in quotation marks ("). Allowed symbols in the prefix: digits, uppercase letters, .,_,-. Example: pattern "MUC-"yyyy0000 will produce invoice numbers like MUC-20190001.
- advanceInvoiceNumberPattern (string, req) [len 1..] - Pattern to generate the advance invoice number. Consists of three parts: custom prefix (optional), date template (optional), and number template (required). use '0' for numbers; 'd' or 'dd' for days; 'M' or 'MM' for months; 'yy' or 'yyyy' for years. To set a custom prefix, enclose it in quotation marks ("). Allowed symbols in the prefix: digits, uppercase letters, .,_,-. Example: pattern "MUC-"yyyy0000 will produce invoice numbers like MUC-20190001.

Example: {"advanceInvoiceNumberPattern":"\"A-\"yyMM00000","areCustomRevenueSubAccountsEnabled":true,"invoiceNumberPattern":"yyMM00000","maxAmountForMinimalInvoices":100.5,"performAccountingForOpenInvoiceActions":true,"showRecipientForEachLineItemOnTheInvoice":true}

Used by (response): [SettingsFeaturesByPropertyIdGet](../../ops/settings/SettingsFeaturesByPropertyIdGet.md)
