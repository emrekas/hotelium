# finance (65 ops)
Back: [index.md](../index.md) | Op files: `../ops/finance/<opId>.md` | Schemas: `../schemas/finance/<Name>.md`
Line: `METHOD /path - summary [operationId] -> ResponseSchema | kind | req: params | body: Schema (?=optional)`

### Folio
GET /finance/v1/folios - Returns a list of all folios. [FinanceFoliosGet] -> FolioListModel | R
POST /finance/v1/folios - Create additional folios for a reservation, or new external folios [FinanceFoliosPost] -> FolioCreatedModel | W | body: CreateFolioModel
GET /finance/v1/folios/$count - Returns number of folios. [FinanceFolios$countGet] -> CountModel | R
GET /finance/v1/folios/{id} - Returns one folio. [FinanceFoliosByIdGet] -> FolioModel | R | req: id
DELETE /finance/v1/folios/{id} - Deletes a folio. [FinanceFoliosByIdDelete] -> 204 | D | req: id
PATCH /finance/v1/folios/{id} - Allows to modify certain properties of a folio [FinanceFoliosByIdPatch] -> 204 | W | req: id | body: Operation[]
HEAD /finance/v1/folios/{id} - Check if the folio exists. [FinanceFoliosByIdHead] -> 200 | R | req: id
### FolioActions
PUT /finance/v1/folio-actions/bulk-move - Move multiple charges from one folio to another. Multiple source folios and multiple target folios can be specified. [FinanceFolio-actionsBulk-movePut] -> 204 | W | body: BulkMoveRequest
POST /finance/v1/folio-actions/{folioId}/allowances - Posts an allowance for a folio [FinanceFolio-actionsByFolioIdAllowancesPost] -> CreatedSubResourceIdModel | W | req: folioId | body: CreateAllowanceForFolioModel
POST /finance/v1/folio-actions/{folioId}/bulk-allowances - Posts allowances for a folio [FinanceFolio-actionsByFolioIdBulk-allowancesPost] -> BulkAllowanceCreatedModel | W | req: folioId | body: CreateAllowanceBulkModel
POST /finance/v1/folio-actions/{folioId}/cancellation-fee - Adds and directly posts a cancellation fee to the folio. If there are any fees configured for the property, an addition… [FinanceFolio-actionsByFolioIdCancellation-feePost] -> AddedChargeModel | W | req: folioId | body: MonetaryValueModel
POST /finance/v1/folio-actions/{folioId}/charges - Adds and directly posts a charge to the folio. If there are any fees configured for the property, an additional charge… [FinanceFolio-actionsByFolioIdChargesPost] -> AddedChargeModel | W | req: folioId | body: CreateChargeModel
POST /finance/v1/folio-actions/{folioId}/charges/{chargeId}/allowances - Posts an allowance for a charge [FinanceFolio-actionsByFolioIdChargesByChargeIdAllowancesPost] -> CreatedSubResourceIdModel | W | req: folioId,chargeId | body: CreateAllowanceForChargeModel
POST /finance/v1/folio-actions/{folioId}/charges/{chargeId}/split - Splits a charge into two using the percent or amount provided Creates an allowance and two new charges. [FinanceFolio-actionsByFolioIdChargesByChargeIdSplitPost] -> SplitChargeResult | W | req: folioId,chargeId | body: SplitChargeRequest
PUT /finance/v1/folio-actions/{folioId}/close - Closes a folio. [FinanceFolio-actionsByFolioIdClosePut] -> 204 | W | req: folioId
POST /finance/v1/folio-actions/{folioId}/correct - Corrects a folio by moving some charges. This operation creates a new folio with the charges from the request. The paym… [FinanceFolio-actionsByFolioIdCorrectPost] -> FolioCreatedModel | W | req: folioId | body: CorrectFolioRequest
PUT /finance/v1/folio-actions/{folioId}/move-all-charges - Move all charges and transitory charges from one folio to another. [FinanceFolio-actionsByFolioIdMove-all-chargesPut] -> 204 | W | req: folioId | body: MoveAllChargesRequest
PUT /finance/v1/folio-actions/{folioId}/move-charges - Move multiple charges, allowances and transitory charges from one folio to another. [FinanceFolio-actionsByFolioIdMove-chargesPut] -> 204 | W | req: folioId | body: MoveChargesRequest
PUT /finance/v1/folio-actions/{folioId}/move-payments - Move multiple payments from one guest/booking folio to another. [FinanceFolio-actionsByFolioIdMove-paymentsPut] -> 204 | W | req: folioId | body: MovePaymentsRequest
POST /finance/v1/folio-actions/{folioId}/no-show-fee - Adds and directly posts a no-show fee to the folio. If there are any fees configured for the property, an additional ch… [FinanceFolio-actionsByFolioIdNo-show-feePost] -> AddedChargeModel | W | req: folioId | body: MonetaryValueModel
POST /finance/v1/folio-actions/{folioId}/payments/{paymentId}/split - Splits a payment into two using the percent or amount provided Creates a refund and two new payments. [FinanceFolio-actionsByFolioIdPaymentsByPaymentIdSplitPost] -> SplitPaymentResult | W | req: folioId,paymentId | body: SplitPaymentRequest
PUT /finance/v1/folio-actions/{folioId}/post-charges - Posts all unposted charges for the whole length of stay. [FinanceFolio-actionsByFolioIdPost-chargesPut] -> 204 | W | req: folioId
PUT /finance/v1/folio-actions/{folioId}/reopen - Reopens a folio. [FinanceFolio-actionsByFolioIdReopenPut] -> 204 | W | req: folioId
POST /finance/v1/folio-actions/{folioId}/transitory-charges - Adds and directly posts a transitory charge to the folio. If there are any fees configured for the property, an additio… [FinanceFolio-actionsByFolioIdTransitory-chargesPost] -> CreatedSubResourceIdModel | W | req: folioId | body: CreateTransitoryChargeModel
### FolioPayments
GET /finance/v1/folios/{folioId}/payments - Get a list of payments. [FinanceFoliosByFolioIdPaymentsGet] -> PaymentListModel | R | req: folioId
POST /finance/v1/folios/{folioId}/payments - Trigger a custom payment for the folio. [FinanceFoliosByFolioIdPaymentsPost] -> PaymentCreatedModel | W | req: folioId | body: CreateCustomPaymentRequest
POST /finance/v1/folios/{folioId}/payments/by-authorization - Captures a specific amount from a pre-authorization and posts it to the folio. [FinanceFoliosByFolioIdPaymentsBy-authorizationPost] -> PaymentCreatedModel | W | req: folioId | body: CreateAuthorizationPaymentRequest
POST /finance/v1/folios/{folioId}/payments/by-link - Creates a link to a payment form where guests can pay. [FinanceFoliosByFolioIdPaymentsBy-linkPost] -> PaymentCreatedModel | W | req: folioId | body: CreatePaymentLinkRequest
POST /finance/v1/folios/{folioId}/payments/by-payment-account - Trigger a payment using the payment account stored on the reservation or booking. [FinanceFoliosByFolioIdPaymentsBy-payment-accountPost] -> PaymentCreatedModel | W | req: folioId | body: CreateAccountPaymentRequest
POST /finance/v1/folios/{folioId}/payments/by-terminal - Trigger a payment on a card terminal for the folio. [FinanceFoliosByFolioIdPaymentsBy-terminalPost] -> PaymentCreatedModel | W | req: folioId | body: CreateTerminalPaymentRequest
GET /finance/v1/folios/{folioId}/payments/{paymentId} - Get a payment by ID. [FinanceFoliosByFolioIdPaymentsByPaymentIdGet] -> FolioPaymentModel | R | req: folioId,paymentId
PUT /finance/v1/folios/{folioId}/payments/{paymentId}/cancel - Cancels a pending payment link. [FinanceFoliosByFolioIdPaymentsByPaymentIdCancelPut] -> 204 | D | req: folioId,paymentId
POST /finance/v1/folios/{folioId}/payments/{paymentId}/refunds - Trigger a refund for a specific payment. [FinanceFoliosByFolioIdPaymentsByPaymentIdRefundsPost] -> RefundCreatedModel | W | req: folioId,paymentId | body: CreatePaymentRefundRequest
GET /finance/v1/folios/{folioId}/refunds - Get a list of refunds. [FinanceFoliosByFolioIdRefundsGet] -> RefundListModel | R | req: folioId
POST /finance/v1/folios/{folioId}/refunds - Trigger a refund for the folio. [FinanceFoliosByFolioIdRefundsPost] -> RefundCreatedModel | W | req: folioId | body: CreateFolioRefundRequest
GET /finance/v1/folios/{folioId}/refunds/{refundId} - Get a refund by ID. [FinanceFoliosByFolioIdRefundsByRefundIdGet] -> RefundModel | R | req: folioId,refundId
### Invoice
GET /finance/v1/invoices - Gets the list of all invoices (the metadata only, not the files). [FinanceInvoicesGet] -> InvoiceListModel | R
POST /finance/v1/invoices - Creates an invoice for one specific folio. [FinanceInvoicesPost] -> InvoiceCreatedModel | W | body: CreateInvoiceRequest
GET /finance/v1/invoices/preview - Gets an invoice preview for one specific folio. [FinanceInvoicesPreviewGet] -> PreviewInvoiceModel | R | req: folioId
GET /finance/v1/invoices/preview-pdf - Gets a preview invoice PDF for one specific folio. [FinanceInvoicesPreview-pdfGet] -> file | R | req: languageCode,folioId
GET /finance/v1/invoices/{id} - Gets invoice data. [FinanceInvoicesByIdGet] -> InvoiceModel | R | req: id
GET /finance/v1/invoices/{id}/pdf - Gets an invoice PDF file. [FinanceInvoicesByIdPdfGet] -> file | R | req: id
### InvoiceAction
PUT /finance/v1/invoice-actions/{id}/cancel - Cancels an invoice [FinanceInvoice-actionsByIdCancelPut] -> 204 | D | req: id | body: CancelInvoiceRequest
PUT /finance/v1/invoice-actions/{id}/pay - Marks an invoice as paid. [FinanceInvoice-actionsByIdPayPut] -> 204 | W | req: id | body: PayInvoiceRequest
### Routing
GET /finance/v1/routings - Get all routings. [FinanceRoutingsGet] -> RoutingListModel | R
POST /finance/v1/routings - Create a routing. [FinanceRoutingsPost] -> RoutingCreatedModel | W | body: CreateRoutingModel
GET /finance/v1/routings/{id} - Get a specific routing. [FinanceRoutingsByIdGet] -> RoutingModel | R | req: id
DELETE /finance/v1/routings/{id} - Delete a routing. [FinanceRoutingsByIdDelete] -> 204 | D | req: id
PATCH /finance/v1/routings/{id} - Modify a routing. [FinanceRoutingsByIdPatch] -> 204 | W | req: id | body: Operation[]
### SubLedger
POST /finance/v1/accounts/aggregate - Aggregates transactions by timestamp for all accounts and a given period. [FinanceAccountsAggregatePost] -> AggregateTransactionListModel | W | req: propertyId,from,to
POST /finance/v1/accounts/aggregate-daily - Aggregates transactions by date (business day) for all accounts and a given period. [FinanceAccountsAggregate-dailyPost] -> AggregateTransactionListModel | W | req: propertyId,from,to
POST /finance/v1/accounts/aggregate-pairs-daily - Aggregates transactions pairs by date (business day) for all accounts and a given period. [FinanceAccountsAggregate-pairs-dailyPost] -> AccountingTransactionPairListModel | W | req: propertyId,from,to
GET /finance/v1/accounts/child-accounts - Returns a list of child accounts for a specified parent account. [FinanceAccountsChild-accountsGet] -> FinanceAccountListModel | R | req: propertyId,parent
POST /finance/v1/accounts/export - Returns transactions filtered by timestamp for a property for a given period. [FinanceAccountsExportPost] -> AccountingTransactionListModel | W | req: propertyId,from,to
POST /finance/v1/accounts/export-daily - Returns transactions filtered by date (business day) for a property for a given period. [FinanceAccountsExport-dailyPost] -> AccountingTransactionListModel | W | req: propertyId,from,to
POST /finance/v1/accounts/export-gross-daily - Returns gross transactions filtered by date (business day) for a property for a given period. [FinanceAccountsExport-gross-dailyPost] -> ExportGrossTransactionListModel | W | req: propertyId,from,to
GET /finance/v1/accounts/schema - Returns the chart of accounts of the subledger. [FinanceAccountsSchemaGet] -> ChartOfAccountsModel | R | req: propertyId
GET /finance/v1/accounts/{number} - Returns one account. [FinanceAccountsByNumberGet] -> FinanceAccountModel | R | req: number,propertyId
GET /finance/v1/external-accounts - Returns a list of external accounts. [FinanceExternal-accountsGet] -> FinanceAccountListModel | R | req: propertyId,folioId
GET /finance/v1/global-accounts - Returns a list of global accounts. [FinanceGlobal-accountsGet] -> FinanceAccountListModel | R | req: propertyId,parent
GET /finance/v1/guest-accounts - Returns a list of guest accounts. [FinanceGuest-accountsGet] -> FinanceAccountListModel | R | req: propertyId,reservationId
### Types
GET /finance/v1/types/currencies - Returns a list of all currencies. [FinanceTypesCurrenciesGet] -> CurrencyListModel | R
GET /finance/v1/types/payment-methods - Returns a list of all supported payment methods. [FinanceTypesPayment-methodsGet] -> PaymentMethodListModel | R
GET /finance/v1/types/service-types - Returns a list of all supported service types. [FinanceTypesService-typesGet] -> ServiceTypeListModel | R
GET /finance/v1/types/vat - Returns a list of all VAT types. [FinanceTypesVatGet] -> VatListModel | R | req: isoCountryCode
