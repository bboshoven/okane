using MoneyBackend.Models.User;
using MoneyBackend.Services.Models.User;

namespace MoneyBackend.Extensions.User
{
    public static class RegisterResultViewModelExtensions
    {
        public static RegisterResultModel AsRegisterResultModel(this RegisterResultViewModel registerResultViewModel)
        {
            return new RegisterResultModel
            {
                UserId = registerResultViewModel.UserId
            };
        }
    }
}
