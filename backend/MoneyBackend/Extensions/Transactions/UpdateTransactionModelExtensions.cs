using MoneyBackend.Models.Transactions;
using MoneyBackend.Services.Models.Transactions;

namespace MoneyBackend.Extensions.Transactions
{
    public static class UpdateTransactionModelExtensions
    {
        public static UpdateTransactionInputModel AsAddTransactionInputModel(this UpdateTransactionModel updateTransactionModel)
        {
            return new UpdateTransactionInputModel
            {
                AccountId = updateTransactionModel.AccountId,
                Amount = updateTransactionModel.Amount,
                At = updateTransactionModel.At,
                ClosePool = updateTransactionModel.ClosePool,
                Description = updateTransactionModel.Description ?? "",
                DestinationAccountId = updateTransactionModel.DestinationAccountId,
                DestinationAccountNumber = updateTransactionModel.DestinationAccountNumber,
                Labels = updateTransactionModel.Labels,
                PoolId = updateTransactionModel.PoolId,
                Id = updateTransactionModel.Id,
            };
        }
    }
}
