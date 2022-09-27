using MoneyBackend.Models.Account;
using MoneyBackend.Services.Models.Account;

namespace MoneyBackend.Extensions.Account
{
    public static class AddAccountInputModelExtensions
    {
        public static AddAccountModel AsAddAccountModel(this AddAccountInputModel addAccountInputModel)
        {
            return new AddAccountModel
            {
                Main = addAccountInputModel.Main,
                Name = addAccountInputModel.Name,
                Number = addAccountInputModel.Number,
                Category = addAccountInputModel.Category
            };
        }
    }
}
