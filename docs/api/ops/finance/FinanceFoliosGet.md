# GET /finance/v1/folios
FinanceFoliosGet | service: finance | tag: Folio | kind: read
Summary: Returns a list of all folios.
Allowed actions are only returned, when the list is filtered by reservation ID.
Auth: oauth2, any of scopes: folios.read, folios.manage, admin | fine-grained permission: core.folios.read

## Parameters
- propertyIds (query, array<string>, opt) - Filter folio list by property IDs
- companyIds (query, array<string>, opt) - Filter folio list by company IDs
- reservationIds (query, array<string>, opt) - Filter folio list by reservation IDs
- bookingIds (query, array<string>, opt) - Filter folio list by booking IDs
- isEmpty (query, boolean, opt) - If set to `true`, only return empty folios (no unmoved [transitory] charges, no unmoved payments, no allowances). If set to `false`, only return non-empty folios
- excludeClosed (query, boolean, opt) - If set to `true`, closed folios are filtered out from the result collection - DEPRECATED: This field will be removed soon. Please use Status=Open instead.
- hasInvoices (query, boolean, opt) - If set to `true`, only folios with invoices are returned. If set to `false`, only folios without invoices are returned. If omitted/`null`, all folios are returned.
- createdFrom (query, string(date-time), opt) - The inclusive start time of the date of creation. Mostly useful for external folios
- createdTo (query, string(date-time), opt) - The exclusive end time of the date of creation. Mostly useful for external folios
- updatedFrom (query, string(date-time), opt) - The inclusive start time of the date of the last update. Mostly useful for external folios
- updatedTo (query, string(date-time), opt) - The exclusive end time of the date of the last update. Mostly useful for external folios
- onlyMain (query, boolean, opt) - If set to `true`, only main folios are returned, otherwise all.
- type (query, string, opt) enum: House|Guest|External|Booking - The type of the folio
- status (query, string, opt) enum: Open|Closed - The status of the folio
- externalFolioCode (query, string, opt) - Allows filtering external folios by code. Useful when you use external folios with custom codes. Specifying this parameter will ignore the Type parameter and treat as if it would be set to "External" instead.
- textSearch (query, string, opt) - This will filter all folios where the provided text is contained in: debitor first name or last name or company name, folio id. The search is case insensitive.
- balanceFilter (query, array<string>, opt) - This will filter reservations based on their balance. You can provide an array of string expressions which all need to apply. Each expression has the form of 'OPERATION_VALUE' where VALUE needs to be of the valid format of the property type and OPERATION can be: 'eq' for equals 'neq' for not equals 'lt' for less than 'gt' for greater than 'lte' for less than or equals 'gte' for greater than or equals For instance 'eq_5' would mean the value should equal 5 'lte_7' would mean the value should be less than or equal to 7
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- sort (query, array<string>, opt) enum: created:asc|created:desc|balance:asc|balance:desc - List of all fields that can be used to sort the results. Possible values are: created:asc, created:desc, balance:asc, balance:desc. All other values will be silently ignored.
- expand (query, array<string>, opt) enum: allowances|allowedActions|transitoryCharges|charges|company|payments|warnings - List of all embedded resources that should be expanded in the response. Possible values are: allowances, allowedActions, transitoryCharges, charges, company, payments, warnings. All other values will be silently ignored.

## Responses
200 Success. -> [FolioListModel](../../schemas/finance/FolioListModel.md)
- folios (array<[FolioItemModel](../../schemas/finance/FolioItemModel.md)>, req) - List of folios.
  - id (string, req) - The id of the folio
  - created (string(date-time), req) - Date of creation
  - updated (string(date-time), req) - Date of update
  - type (string) enum: House|Guest|External|Booking - The folio type
  - debitor ([FolioDebitorModel](../../schemas/finance/FolioDebitorModel.md))
  - closingDate (string(date), null) - The date when the folio has been closed
  - isMainFolio (boolean) - Set to `true` if this is the main folio for the reservation
  - isEmpty (boolean) - Set to `true` if the folio has no unmoved [transitory] charges, unmoved payments, and allowances.
  - reservation ([EmbeddedReservationModel](../../schemas/finance/EmbeddedReservationModel.md))
  - bookingId (string, null) - The id of the booking linked to this folio
  - company ([EmbeddedCompanyModel](../../schemas/finance/EmbeddedCompanyModel.md))
  - balance ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - checkedOutOnAccountsReceivable (boolean) - Set to true, if the folio has been checked out on accounts receivable
  - folioWarnings (array<string>, null) enum: IncompleteBillingAddress|IncompleteBillingDetails|DepositNotInvoiced - Depending on the state of the folio, certain warnings are shown. This list includes all folio warnings.
  - allowedActions (array<string>, null) enum: AddCharge|AddDepositItem|AddAllowance|AddCancellationFee|AddNoShowFee|AddPayment|AddRefund|CheckoutOnAr|Close|PostOpenCharges|CorrectFolio|ChangeAddress|ChangeAddressWithSimpleDebitor|Delete|Reopen|CreateInvoice|CreateAdvanceInvoice|CancelLastInvoice|CreateInvoiceWithSimpleDebitor|CreatePrepaymentNotice|CreateProFormaInvoice|CreateDepositReceipt|PreviewInvoice|CreateDepositInvoice - Depending on the state of the folio, certain actions are allowed or not. This list includes all actions you can perform on this folio.
  - relatedInvoices (array<[EmbeddedInvoiceModel](../../schemas/finance/EmbeddedInvoiceModel.md)>, null) - All invoices that have been created for this folio. This is only set on folios of type 'guest'
  - status (string, req) enum: Open|Closed|ClosedWithInvoice - Status of the folio
  - charges (array<[ChargeModel](../../schemas/finance/ChargeModel.md)>, null) - The list of charges
  - allowances (array<[AllowanceModel](../../schemas/finance/AllowanceModel.md)>, null) - The list of allowances
  - transitoryCharges (array<[TransitoryChargeModel](../../schemas/finance/TransitoryChargeModel.md)>, null) - The list of transitory charges
  - payments (array<[PaymentModel](../../schemas/finance/PaymentModel.md)>, null) - The list of payments
- count (integer(int64), req) - Total count of items
204 No folios found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [FolioListModel](../../schemas/finance/FolioListModel.md) ; feeds: [FinanceExternal-accountsGet](FinanceExternal-accountsGet.md), [FinanceFolio-actionsByFolioIdAllowancesPost](FinanceFolio-actionsByFolioIdAllowancesPost.md), [FinanceFolio-actionsByFolioIdBulk-allowancesPost](FinanceFolio-actionsByFolioIdBulk-allowancesPost.md), [FinanceFolio-actionsByFolioIdCancellation-feePost](FinanceFolio-actionsByFolioIdCancellation-feePost.md), [FinanceFolio-actionsByFolioIdChargesByChargeIdAllowancesPost](FinanceFolio-actionsByFolioIdChargesByChargeIdAllowancesPost.md), [FinanceFolio-actionsByFolioIdChargesByChargeIdSplitPost](FinanceFolio-actionsByFolioIdChargesByChargeIdSplitPost.md), +34 more
