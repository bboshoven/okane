using MoneyBackend.Models.Account;
using MoneyBackend.Services.Models.Account;

namespace MoneyBackend.Extensions.Account
{
    public static class AccountModelExtensions
    {
        public static AccountViewModel AsAccountViewModel(this AccountModel accountModel)
        {
            return new AccountViewModel
            {
                ChangedAt = accountModel.ChangedAt,
                CreatedAt = accountModel.CreatedAt,
                DeletedAt = accountModel.DeletedAt,
                Id = accountModel.Id,
                Main = accountModel.Main,
                Name = accountModel.Name,
                Number = accountModel.Number,
                Category = accountModel.Category
            };
        }
    }
}
