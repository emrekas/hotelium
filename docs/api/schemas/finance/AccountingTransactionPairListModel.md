# finance/AccountingTransactionPairListModel
type: object | 1 op

## Fields
- accountTransactionPairs (array<[AccountingTransactionPairModel](AccountingTransactionPairModel.md)>, req) - The list of aggregated transaction pairs

Example: {"accountTransactionPairs":[{"amount":{"amount":100,"currency":"EUR"},"creditedAccount":{"name":"Receivables","number":"1200","type":"Receivables"},"debitedAccount":{"name":"Liabilities","number":"3000","type":"Liabilities"}}]}

Used by (response): [FinanceAccountsAggregate-pairs-dailyPost](../../ops/finance/FinanceAccountsAggregate-pairs-dailyPost.md)
