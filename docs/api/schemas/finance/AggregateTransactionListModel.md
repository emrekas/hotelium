# finance/AggregateTransactionListModel
type: object | 2 ops

## Fields
- aggregations (array<[AggregateTransactionItemModel](AggregateTransactionItemModel.md)>, req) - Aggregated data for the main accounts.
- total ([AggregatesTotalModel](AggregatesTotalModel.md), req)

Used by (response): [FinanceAccountsAggregate-dailyPost](../../ops/finance/FinanceAccountsAggregate-dailyPost.md), [FinanceAccountsAggregatePost](../../ops/finance/FinanceAccountsAggregatePost.md)
