# finance/ChartOfAccountsModel
type: object | 1 op

## Fields
- globalAccounts (array<[SlimFinanceAccountModel](SlimFinanceAccountModel.md)>, req) - The predefined list of global accounts of a property's subledger
- guestAccounts (array<[SlimFinanceAccountModel](SlimFinanceAccountModel.md)>, req) - The predefined list of guest specific accounts of a property's subledger.
- externalAccounts (array<[SlimFinanceAccountModel](SlimFinanceAccountModel.md)>, req) - The predefined list of external accounts of a property's subledger.
- bookingAccounts (array<[SlimFinanceAccountModel](SlimFinanceAccountModel.md)>, req) - The predefined list of booking accounts of a property's subledger.

Used by (response): [FinanceAccountsSchemaGet](../../ops/finance/FinanceAccountsSchemaGet.md)
