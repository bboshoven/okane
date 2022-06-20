using MoneyBackend.Models.User;
using MoneyBackend.Services.Models.User;

namespace MoneyBackend.Extensions.User
{
    public static class RegisterModelExtensions
    {
        public static RegisterInputModel AsRegisterInputModel(this RegisterModel registerModel)
        {
            return new RegisterInputModel
            {
                Password = registerModel.Password,
                RepeatPassword = registerModel.RepeatPassword,
                UserName = registerModel.UserName
            };
        }
    }
}
