using MoneyBackend.Models.Transactions;
using MoneyBackend.Services.Models.Transactions;

namespace MoneyBackend.Extensions.Transactions
{
    public static class TransactionImportResultModelExtensions
    {
        public static TransactionImportResultViewModel AsTransactionImportResultViewModel(this TransactionImportResultModel result)
        {
            return new TransactionImportResultViewModel
            {
                Imported = result.Imported,
                Skipped = result.Skipped
            };
        }
    }
}
