using MoneyBackend.Models.Transactions;
using MoneyBackend.Services.Models.Transactions;

namespace MoneyBackend.Extensions.Transactions
{
    public static class AddTransactionInputModelExtensions
    {
        public static AddTransactionModel AsAddTransactionModel(this AddTransactionInputModel addTransactionInputModel)
        {
            return new AddTransactionModel
            {
                AccountId = addTransactionInputModel.AccountId,
                Amount = addTransactionInputModel.Amount,
                At = addTransactionInputModel.At,
                ClosePool = addTransactionInputModel.ClosePool,
                Description = addTransactionInputModel.Description ?? "",
                DestinationAccountId = addTransactionInputModel.DestinationAccountId,
                DestinationAccountNumber = addTransactionInputModel.DestinationAccountNumber,
                Labels = addTransactionInputModel.Labels,
                PoolId = addTransactionInputModel.PoolId
            };
        }
    }
}
