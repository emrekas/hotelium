# inventory/CreatePropertyModel
type: object | 2 ops

## Fields
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the property that can be shown in reports and table views
- name (map<string,string>, req) - The name for the property
- companyName (string, req) [len 1..] - The legal name of the company running the property.
- managingDirectors (string, null) - The managing director(s) of the company, as they should appear on invoices
- commercialRegisterEntry (string, req) [len 1..] - The entry in the Commercial Reigster of the company running the property, as it should appear on invoices
- taxId (string, req) [len 1..] - The Tax-ID of the company running the property, as it should appear on invoices
- description (map<string,string>, null) - The description for the property
- location ([CreateAddressModel](CreateAddressModel.md), req)
- bankAccount ([BankAccountModel](BankAccountModel.md))
- paymentTerms (map<string,string>, req) - The payment terms used for all rate plans
- timeZone (string, req) [len 1..] - The time zone name of the property from the IANA Time Zone Database. (see: https://en.wikipedia.org/wiki/List_of_tz_database_time_zones)
- defaultCheckInTime (string, req) - The default check-in time
- defaultCheckOutTime (string, req) - The default check-out time
- currencyCode (string, req) - The currency a property works with.

Used by (request): [InventoryPropertiesPost](../../ops/inventory/InventoryPropertiesPost.md), [InventoryProperty-actionsByIdClonePost](../../ops/inventory/InventoryProperty-actionsByIdClonePost.md)
