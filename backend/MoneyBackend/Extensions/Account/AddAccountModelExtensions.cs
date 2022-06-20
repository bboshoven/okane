using MoneyBackend.Models.Account;
using MoneyBackend.Services.Models.Account;

namespace MoneyBackend.Extensions.Account
{
    public static class AddAccountModelExtensions
    {
        public static AddAccountInputModel AsUpdateAccountInputModel(this AddAccountModel addAccountModel)
        {
            return new AddAccountInputModel
            {
                Main = addAccountModel.Main,
                Name = addAccountModel.Name,
                Number = addAccountModel.Number
            };
        }
    }
}
