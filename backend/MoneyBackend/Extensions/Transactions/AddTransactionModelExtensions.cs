using MoneyBackend.Models.Transactions;
using MoneyBackend.Services.Models.Transactions;

namespace MoneyBackend.Extensions.Transactions
{
    public static class AddTransactionModelExtensions
    {
        public static AddTransactionInputModel AsAddTransactionInputModel(this AddTransactionModel addTransactionModel)
        {
            return new AddTransactionInputModel
            {
                AccountId = addTransactionModel.AccountId,
                Amount = addTransactionModel.Amount,
                At = addTransactionModel.At,
                ClosePool = addTransactionModel.ClosePool,
                Description = addTransactionModel.Description,
                DestinationAccountId = addTransactionModel.DestinationAccountId,
                DestinationAccountNumber = addTransactionModel.DestinationAccountNumber,
                Labels = addTransactionModel.Labels,
                PoolId = addTransactionModel.PoolId
            };
        }
    }
}
