using MoneyBackend.Models.Transactions;
using MoneyBackend.Services.Models.Transactions;

namespace MoneyBackend.Extensions.Transactions
{
    public static class TransactionModelExtensions
    {
        public static TransactionViewModel AsTransactionViewModel(this TransactionModel transactionModel)
        {
            return new TransactionViewModel
            {
                AccountId = transactionModel.AccountId,
                AccountName = transactionModel.AccountName ?? "",
                AccountNumber = transactionModel.AccountNumber ?? "",
                AccountCategory = transactionModel.AccountCategory,
                Amount = transactionModel.Amount,
                At = transactionModel.At,
                ChangedAt = transactionModel.ChangedAt,
                CreatedAt = transactionModel.CreatedAt,
                DeletedAt = transactionModel.DeletedAt,
                Description = transactionModel.Description,
                DestinationAccountId = transactionModel.DestinationAccountId,
                DestinationAccountName = transactionModel.DestinationAccountName,
                DestinationAccountNumber = transactionModel.DestinationAccountNumber,
                DestinationAccountCategory = transactionModel.DestinationAccountCategory,
                Id = transactionModel.Id,
                Labels = transactionModel.Labels,
                PoolId = transactionModel.PoolId,
            };
        }
    }
}
