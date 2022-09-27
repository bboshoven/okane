using MoneyBackend.Models.Transactions;
using MoneyBackend.Services.Models.Transactions;

namespace MoneyBackend.Extensions.Transactions
{
    public static class TransactionViewModelExtensions
    {
        public static TransactionModel AsTransactionModel(this TransactionViewModel transactionViewModel)
        {
            return new TransactionModel
            {
                AccountId = transactionViewModel.AccountId,
                AccountName = transactionViewModel.AccountName,
                AccountNumber = transactionViewModel.AccountNumber,
                AccountCategory = transactionViewModel.AccountCategory,
                Amount = transactionViewModel.Amount,
                At = transactionViewModel.At,
                ChangedAt = transactionViewModel.ChangedAt,
                CreatedAt = transactionViewModel.CreatedAt,
                DeletedAt = transactionViewModel.DeletedAt,
                Description = transactionViewModel.Description,
                DestinationAccountId = transactionViewModel.DestinationAccountId,
                DestinationAccountName = transactionViewModel.DestinationAccountName,
                DestinationAccountNumber = transactionViewModel.DestinationAccountNumber,
                DestinationAccountCategory = transactionViewModel.DestinationAccountCategory,
                Id = transactionViewModel.Id,
                Labels = transactionViewModel.Labels,
                PoolId = transactionViewModel.PoolId,
            };
        }
    }
}
