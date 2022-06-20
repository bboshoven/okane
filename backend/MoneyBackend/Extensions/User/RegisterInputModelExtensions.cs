using MoneyBackend.Models.User;
using MoneyBackend.Services.Models.User;

namespace MoneyBackend.Extensions.User
{
    public static class RegisterInputModelExtensions
    {
        public static RegisterModel AsRegisterInputModel(this RegisterInputModel registerInputModel)
        {
            return new RegisterModel
            {
                Password = registerInputModel.Password ?? "",
                RepeatPassword = registerInputModel.RepeatPassword ?? "",
                UserName = registerInputModel.UserName ?? ""
            };
        }
    }
}
