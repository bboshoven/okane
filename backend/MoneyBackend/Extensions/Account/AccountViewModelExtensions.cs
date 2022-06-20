using MoneyBackend.Models.Account;
using MoneyBackend.Services.Models.Account;

namespace MoneyBackend.Extensions.Account
{
    public static class AccountViewModelExtensions
    {
        public static AccountModel AsAccountModel(this AccountViewModel accountModel)
        {
            return new AccountModel
            {
                ChangedAt = accountModel.ChangedAt,
                CreatedAt = accountModel.CreatedAt,
                DeletedAt = accountModel.DeletedAt,
                Id = accountModel.Id,
                Main = accountModel.Main,
                Name = accountModel.Name,
                Number = accountModel.Number
            };
        }
    }
}
