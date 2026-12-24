# inventory/PropertyModel
type: object | 1 op
With this request you can create a new property

## Fields
- id (string, req) - The property id
- code (string, req) - The code for the property that can be shown in reports and table views
- propertyTemplateId (string, null) - The id of the property used as a template while creating the property
- isTemplate (boolean, req) - Whether the property can be used as a template for other properties
- name (map<string,string>, req) - The name for the property
- description (map<string,string>, null) - The description for the property
- companyName (string, req) [len 1..] - The legal name of the company running the property.
- managingDirectors (string, null) - The managing director(s) of the company, as they should appear on invoices
- commercialRegisterEntry (string, req) [len 1..] - The entry in the Commercial Register of the company running the property, as it should appear on invoices
- taxId (string, req) [len 1..] - The Tax-ID of the company running the property, as it should appear on invoices
- location ([AddressModel](AddressModel.md), req)
- bankAccount ([BankAccountModel](BankAccountModel.md))
- paymentTerms (map<string,string>, req) - The payment terms used for all rate plans
- timeZone (string, req) [len 1..] - The time zone name of the property from the IANA Time Zone Database. (see: https://en.wikipedia.org/wiki/List_of_tz_database_time_zones)
- currencyCode (string, req) - The currency a property works with.
- created (string(date-time), req) - Date of creation
- status (string, req) enum: Test|Live - The status of the property
- isArchived (boolean, req) - Is the property archived
- actions (array<[ActionModel[PropertyAction,NotAllowedPropertyActionReason]](ActionModel_PropertyAction_NotAllowedPropertyActionReason.md)>, null) - The list of actions for this property

Used by (response): [InventoryPropertiesByIdGet](../../ops/inventory/InventoryPropertiesByIdGet.md)
