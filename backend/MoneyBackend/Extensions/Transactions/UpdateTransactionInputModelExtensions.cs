using MoneyBackend.Models.Transactions;
using MoneyBackend.Services.Models.Transactions;

namespace MoneyBackend.Extensions.Transactions
{
    public static class UpdateTransactionInputModelExtensions
    {
        public static UpdateTransactionModel AsUpdateTransactionModel(this UpdateTransactionInputModel updateTransactionInputModel)
        {
            return new UpdateTransactionModel
            {
                AccountId = updateTransactionInputModel.AccountId,
                Amount = updateTransactionInputModel.Amount,
                At = updateTransactionInputModel.At,
                ClosePool = updateTransactionInputModel.ClosePool,
                Description = updateTransactionInputModel.Description ?? "",
                DestinationAccountId = updateTransactionInputModel.DestinationAccountId,
                DestinationAccountNumber = updateTransactionInputModel.DestinationAccountNumber,
                Labels = updateTransactionInputModel.Labels,
                PoolId = updateTransactionInputModel.PoolId,
                Id = updateTransactionInputModel.Id,
            };
        }
    }
}
