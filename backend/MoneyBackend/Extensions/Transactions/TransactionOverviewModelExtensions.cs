using MoneyBackend.Extensions.Common;
using MoneyBackend.Models.Transactions;
using MoneyBackend.Services.Models.Transactions;
using System.Linq;

namespace MoneyBackend.Extensions.Transactions
{
    public static class TransactionOverviewModelExtensions
    {
        public static TransactionOverviewViewModel AsTransactionOverviewViewModel(this TransactionOverviewModel transactionOverviewModel)
        {
            return new TransactionOverviewViewModel
            {
                Accounts = transactionOverviewModel.Accounts.Select(a => a.AsDropdownViewModel()),
                Labels = transactionOverviewModel.Labels,
                Pools = transactionOverviewModel.Pools.Select(a => a.AsDropdownViewModel()),
            };
        }
    }
}
