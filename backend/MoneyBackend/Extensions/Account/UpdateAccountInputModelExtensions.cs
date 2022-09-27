using MoneyBackend.Models.Account;
using MoneyBackend.Services.Models.Account;

namespace MoneyBackend.Extensions.Account
{
    public static class UpdateAccountInputModelExtensions
    {
        public static UpdateAccountModel AsUpdateAccountModel(this UpdateAccountInputModel updateAccountInputModel)
        {
            return new UpdateAccountModel
            {
                Id = updateAccountInputModel.Id,
                Main = updateAccountInputModel.Main,
                Name = updateAccountInputModel.Name,
                Number = updateAccountInputModel.Number,
                Category = updateAccountInputModel.Category
            };
        }
    }
}
