using MoneyBackend.Models.Account;
using MoneyBackend.Services.Models.Account;

namespace MoneyBackend.Extensions.Account
{
    public static class AccountTotalsViewModelExtensions
    {
        public static AccountTotalsModel AsAccountTotalsModel(this AccountTotalsViewModel accountTotalsViewModel)
        {
            return new AccountTotalsModel
            {
                ChangedAt = accountTotalsViewModel.ChangedAt,
                Total = accountTotalsViewModel.Total,
                CreatedAt = accountTotalsViewModel.CreatedAt,
                DeletedAt = accountTotalsViewModel.DeletedAt,
                Id = accountTotalsViewModel.Id,
                Main = accountTotalsViewModel.Main,
                Name = accountTotalsViewModel.Name,
                Number = accountTotalsViewModel.Number,
            };
        }
    }
}
