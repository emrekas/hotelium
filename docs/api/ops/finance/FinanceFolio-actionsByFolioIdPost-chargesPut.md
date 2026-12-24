# PUT /finance/v1/folio-actions/{folioId}/post-charges
FinanceFolio-actionsByFolioIdPost-chargesPut | service: finance | tag: FolioActions | kind: write
Summary: Posts all unposted charges for the whole length of stay.
Use this call for cases when the folio should be closed early. For example, when a guest wants to get the invoice right after the check-in
As posting charges before the service is delivered is potentially risky, this operation will fail if there are any unposted charges
further in the future than 7 days.
Posting open charges is only possible for fully prepaid folios.
Requires 'allowed action': PostOpenCharges.
Auth: oauth2, any of scopes: folios.manage, admin | fine-grained permission: core.folios.post_unposted_charges

## Parameters
- folioId (path, string, req) - The folio ID

## Responses
204 Success.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
