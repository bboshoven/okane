using MoneyBackend.Extensions.Common;
using MoneyBackend.Models.Transactions;
using MoneyBackend.Services.Models.Transactions;
using System.Linq;

namespace MoneyBackend.Extensions.Transactions
{
    public static class TransactionOverviewViewModelExtensions
    {
        public static TransactionOverviewModel AsTransactionOverviewModel(this TransactionOverviewViewModel transactionOverviewViewModel)
        {
            return new TransactionOverviewModel
            {
                Accounts = transactionOverviewViewModel.Accounts.Select(a => a.AsDropdownModel()),
                Labels = transactionOverviewViewModel.Labels,
                Pools = transactionOverviewViewModel.Pools.Select(a => a.AsDropdownModel()),
            };
        }
    }
}
