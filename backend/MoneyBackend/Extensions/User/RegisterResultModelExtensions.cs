using MoneyBackend.Models.User;
using MoneyBackend.Services.Models.User;

namespace MoneyBackend.Extensions.User
{
    public static class RegisterResultModelExtensions
    {
        public static RegisterResultViewModel AsRegisterResultViewModel(this RegisterResultModel registerResultModel)
        {
            return new RegisterResultViewModel
            {
                UserId = registerResultModel.UserId
            };
        }
    }
}
