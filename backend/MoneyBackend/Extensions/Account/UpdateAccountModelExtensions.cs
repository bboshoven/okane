using MoneyBackend.Models.Account;
using MoneyBackend.Services.Models.Account;

namespace MoneyBackend.Extensions.Account
{
    public static class UpdateAccountModelExtensions
    {
        public static UpdateAccountInputModel AsUpdateAccountInputModel(this UpdateAccountModel updateAccountModel)
        {
            return new UpdateAccountInputModel
            {
                Id = updateAccountModel.Id,
                Main = updateAccountModel.Main,
                Name = updateAccountModel.Name,
                Number = updateAccountModel.Number
            };
        }
    }
}
