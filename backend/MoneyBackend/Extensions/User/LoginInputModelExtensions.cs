using MoneyBackend.Models.User;
using MoneyBackend.Services.Models.User;

namespace MoneyBackend.Extensions.User
{
    public static class LoginInputModelExtensions
    {
        public static LoginModel AsLoginInputModel(this LoginInputModel loginInputModel)
        {
            return new LoginModel
            {
                Password = loginInputModel.Password,
                UserName = loginInputModel.UserName,
            };
        }
    }
}
