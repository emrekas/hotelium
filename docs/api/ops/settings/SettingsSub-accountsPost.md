# POST /settings/v1/sub-accounts
SettingsSub-accountsPost | service: settings | tag: CustomSubAccounts | kind: write
Summary: Create a sub-account.
Create a sub-account.
Auth: oauth2, any of scopes: subledger.manage, setup.manage, admin | fine-grained permission: core.sub_accounts.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateCustomSubAccountModel](../../schemas/settings/CreateCustomSubAccountModel.md)
- propertyId (string, req) - ID of the property
- code (string, req) [pattern ^[a-zA-Z0-9]+$] - Code of the sub-account. Has to be unique per property, and must not be one of the reserved codes: - Unspecified - System - Normal - Reduced - VeryReduced - Special - Null - Without
- name (string, req) [len 1..] - Name of the sub-account
- type (string, req) enum: Other|Accommodation|FoodAndBeverages - Service type of the sub-account

## Responses
201 Creation of the new sub-account was successful. -> [CustomSubAccountCreatedModel](../../schemas/settings/CustomSubAccountCreatedModel.md) [headers: Location]
- id (string, req) [len 1..] - The ID of the sub-account

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateCustomSubAccountModel](../../schemas/settings/CreateCustomSubAccountModel.md), [CustomSubAccountCreatedModel](../../schemas/settings/CustomSubAccountCreatedModel.md) ; needs: body.propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
