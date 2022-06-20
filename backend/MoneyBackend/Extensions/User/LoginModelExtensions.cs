using MoneyBackend.Models.User;
using MoneyBackend.Services.Models.User;

namespace MoneyBackend.Extensions.User
{
    public static class LoginModelExtensions
    {
        public static LoginInputModel AsLoginInputModel(this LoginModel loginModel)
        {
            return new LoginInputModel
            {
                Password = loginModel.Password,
                UserName = loginModel.UserName,
            };
        }
    }
}
