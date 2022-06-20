using MoneyBackend.Models.Account;
using MoneyBackend.Services.Models.Account;

namespace MoneyBackend.Extensions.Account
{
    public static class AccountTotalsModelExtensions
    {
        public static AccountTotalsViewModel AsAccountTotalsViewModel(this AccountTotalsModel accountTotalsModel)
        {
            return new AccountTotalsViewModel
            {
                ChangedAt = accountTotalsModel.ChangedAt,
                Total = accountTotalsModel.Total,
                CreatedAt = accountTotalsModel.CreatedAt,
                DeletedAt = accountTotalsModel.DeletedAt,
                Id = accountTotalsModel.Id,
                Main = accountTotalsModel.Main,
                Name = accountTotalsModel.Name,
                Number = accountTotalsModel.Number,
            };
        }
    }
}
