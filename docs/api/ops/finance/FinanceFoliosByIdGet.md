# GET /finance/v1/folios/{id}
FinanceFoliosByIdGet | service: finance | tag: Folio | kind: read
Summary: Returns one folio.
Get a folio by ID.
Auth: oauth2, any of scopes: folios.read, folios.manage, admin | fine-grained permission: core.folios.read

## Parameters
- id (path, string, req) - The ID of the folio.
- expand (query, array<string>, opt) enum: folios - List of all embedded resources that should be expanded in the response. Possible values are: folios. All other values will be silently ignored.

## Responses
200 Success -> [FolioModel](../../schemas/finance/FolioModel.md)
- id (string, req) - The id of the folio
- created (string(date-time), req) - Date of creation
- updated (string(date-time), req) - Date of update
- type (string) enum: House|Guest|External|Booking - The folio type
- debitor ([FolioDebitorModel](../../schemas/finance/FolioDebitorModel.md))
  - type (string, null) enum: Booker|PrimaryGuest|Company|AdditionalGuest|Property - Whether the debitor is the booker, the primary guest, an additional guest, or the company. When the folio has a company, the only possible value is 'Company'. 'Property' is a reserved type for the house folio.
  - title (string, null) enum: Mr|Ms|Dr|Prof|Mrs|Other - Title
  - firstName (string, null) - First name
  - name (string, null) - Last name
  - address ([NonStrictAddressModel](../../schemas/finance/NonStrictAddressModel.md))
  - company ([CompanyInfoModel](../../schemas/finance/CompanyInfoModel.md))
  - personalTaxId (string, null) - Debitor's Tax Id if debitor is a person
  - reference (string, null) [len ..400] - Any additional information about the debitor that should be present on the invoice
  - email (string, null) - Debitor's email
  - phone (string, null) - Debitor's phone
- closingDate (string(date), null) - The date when the folio has been closed
- reservation ([EmbeddedReservationModel](../../schemas/finance/EmbeddedReservationModel.md))
  - id (string, req) - Reservation id
  - bookingId (string, req) - Booking id
- bookingId (string, null) - The id of the booking linked to this folio
- company ([EmbeddedCompanyModel](../../schemas/finance/EmbeddedCompanyModel.md))
  - id (string, req) - The company ID
  - code (string, null) - The code of the company
  - name (string, null) - The name of the company
  - canCheckOutOnAr (boolean, null) - Whether or not the company can check out on AR
- property ([EmbeddedPropertyModel](../../schemas/finance/EmbeddedPropertyModel.md), req)
  - id (string, req) - The property id
  - code (string, null) - The code for the property that can be shown in reports and table views
  - name (string, null) - The name for the property
  - description (string, ro, null) - The description for the property
- charges (array<[ChargeModel](../../schemas/finance/ChargeModel.md)>, null) - The list of charges
  - id (string, req) - ID for charges. This is unique within one folio.
  - serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages|CancellationFees|NoShow|CityTax|SecondCityTax|LocalTax|ConsumptionTax - The type of the service or good
  - name (string, req) [len 1..] - The name, article number, or other description of this charge
  - translatedNames (map<string,string>, null) - The name, article number, or other description of this charge translated in different languages
  - isPosted (boolean, req) - Status: is this already posted?
  - serviceDate (string(date), req) - The day when the line item is (or was) due to be charged.
  - created (string(date-time), req) - Date of creation
  - movedFrom ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - movedTo ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - movedReason (string, null) - A reason why move operation was performed
  - routedFrom ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - routedTo ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - amount ([AmountModel](../../schemas/finance/AmountModel.md), req)
  - receipt (string, null) - Receipt for this transaction
  - groupId (string, null) - Identifier used for grouping related charges together
  - subAccountId (string, null) - ID of the custom sub-account the charge has been posted to
  - quantity (integer(int32), req) - The count of services provided
  - type (string, req) enum: Direct|TimeSlice|IncludedService|ExtraService|CityTax|NoShowFee|CancellationFee|ServiceFee|Tax|SecondCityTax|GuestLevy - The type of the charge
- transitoryCharges (array<[TransitoryChargeModel](../../schemas/finance/TransitoryChargeModel.md)>, null) - The list of charges
  - id (string, req) - ID for transitory charge. This is unique within one folio.
  - name (string, req) [len 1..] - The name, article number, or other description of this item
  - amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - serviceType (string, null) enum: Other|Accommodation|FoodAndBeverages|CancellationFees|NoShow|CityTax|SecondCityTax|LocalTax|ConsumptionTax - The service type of this transitory charge. As revenue and VAT of transitory charges are not recorded for the hotel, this is just FYI.
  - serviceDate (string(date), req) - The date when this charge was added.
  - created (string(date-time), req) - Date of creation
  - receipt (string, null) - Receipt for this transaction
  - movedFrom ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - movedTo ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - movedReason (string, null) - A reason why move operation was performed
  - quantity (integer(int32), req) - The count of services provided
- payments (array<[PaymentModel](../../schemas/finance/PaymentModel.md)>, null) - The list of payments - DEPRECATED: This field will be removed on July 3rd 2020. Use GET /finance/v1/folios/{folioId}/payments or GET /finance/v1/folios/{folioId}/refunds instead.
  - id (string, req) - Id of the payment. This is unique within one folio.
  - method (string, req) enum: Cash|BankTransfer|CreditCard|Invoice|Amex|VisaCredit|VisaDebit|MasterCard|MasterCardDebit|Maestro|GiroCard|DiscoverCard|Diners|Jcb|BookingCom|VPay|PayPal|Postcard|Reka|Twint|Lunchcheck|Voucher|ChinaUnionPay|Other|Cheque|Airbnb|HolidayCheck|PspCash|PspDebit|PspBanking|PspOpenInvoice|PspWallet|Representation|IDeal - The Payment Method.
  - amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - externalReference ([ExternalReference](../../schemas/finance/ExternalReference.md))
  - receipt (string, null) - Receipt for the payment. For payments done by the payment service provider integration, this is the same as the pspReference.
  - paymentDate (string(date-time)) - The date when the payment was done
  - movedFrom ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - movedTo ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - movedReason (string, null) - A reason why move operation was performed
  - sourcePaymentId (string, null) - A link to the original payment in case of splitting payments
  - depositEntryId (string, null) - Id of the deposit entry this payment was classified as, if any
  - businessDate (string(date), req) - The business date of the payment
- pendingPayments (array<[PendingPaymentModel](../../schemas/finance/PendingPaymentModel.md)>, null) - The list of pending payments - DEPRECATED: This field will be removed on July 3rd 2020. Use GET /finance/v1/folios/{folioId}/payments instead.
  - id (string, req) - Id of the payment task.
  - amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - terminalId (string, null) - The terminal used for the payment.
- allowances (array<[AllowanceModel](../../schemas/finance/AllowanceModel.md)>, null) - The list of allowances
  - id (string, req) - ID for allowances. This is unique within one folio.
  - amount ([AmountModel](../../schemas/finance/AmountModel.md), req)
  - reason (string, req) [len 1..] - Reason why this allowance was posted
  - serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages|CancellationFees|NoShow|CityTax|SecondCityTax|LocalTax|ConsumptionTax
  - serviceDate (string(date), req)
  - created (string(date-time), req) - Date of creation
  - movedFrom ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - movedTo ([EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md))
  - movedReason (string, null) - A reason why move operation was performed
  - sourceChargeId (string, null) - ID of a charge allowance posted for. `Null` if posted for folio
  - subAccountId (string, null) - ID of the custom sub-account the allowance has been posted to
- balance ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- checkedOutOnAccountsReceivable (boolean) - Set to `true`, if the folio has been checked out on accounts receivable. If you create an invoice from this folio, it will display the outstanding payments
- isMainFolio (boolean) - Set to `true` if this is a main folio for the reservation
- isEmpty (boolean) - Set to `true` if the folio has no unmoved [transitory] charges, unmoved payments, and allowances.
- relatedFolios (array<[EmbeddedFolioModel](../../schemas/finance/EmbeddedFolioModel.md)>, null) - All folios that are related to this folio. Either because they belong to the same reservation/booking or charges were moved/routed between them. It is only set on folios of type 'guest', 'booking', and 'external'.
  - id (string, req) - Folio ID
  - debitor (string, null) - Name of the debitor - the one who will pay the bill
- relatedInvoices (array<[EmbeddedInvoiceModel](../../schemas/finance/EmbeddedInvoiceModel.md)>, null) - All invoices that have been created for this folio. This is only set on folios of type 'guest'
  - id (string, req) - Invoice id
- folioWarnings (array<string>, null) enum: IncompleteBillingAddress|IncompleteBillingDetails|DepositNotInvoiced - Depending on the state of the folio, certain warnings are shown. This list includes all folio warnings.
- allowedActions (array<string>, null) enum: AddCharge|AddDepositItem|AddAllowance|AddCancellationFee|AddNoShowFee|AddPayment|AddRefund|CheckoutOnAr|Close|PostOpenCharges|CorrectFolio|ChangeAddress|ChangeAddressWithSimpleDebitor|Delete|Reopen|CreateInvoice|CreateAdvanceInvoice|CancelLastInvoice|CreateInvoiceWithSimpleDebitor|CreatePrepaymentNotice|CreateProFormaInvoice|CreateDepositReceipt|PreviewInvoice|CreateDepositInvoice - Depending on the state of the folio, certain actions are allowed or not. This list includes all actions you can perform on this folio.
- allowedPayment (number(double)) - The maximum payment that can be posted on this folio
- maximumAllowance (number(double)) - The maximum allowance (gross) that can be posted on this folio
- status (string, req) enum: Open|Closed|ClosedWithInvoice - Status of the folio

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [FolioModel](../../schemas/finance/FolioModel.md) ; needs: id <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md) ; feeds: [BookingAuthorizationsBy-terminalPost](../booking/BookingAuthorizationsBy-terminalPost.md), [BookingPayment-accountsBy-terminalPost](../booking/BookingPayment-accountsBy-terminalPost.md), [FinanceFolio-actionsByFolioIdChargesByChargeIdAllowancesPost](FinanceFolio-actionsByFolioIdChargesByChargeIdAllowancesPost.md), [FinanceFolio-actionsByFolioIdChargesByChargeIdSplitPost](FinanceFolio-actionsByFolioIdChargesByChargeIdSplitPost.md), [FinanceFoliosByFolioIdPaymentsBy-terminalPost](FinanceFoliosByFolioIdPaymentsBy-terminalPost.md)
