using MoneyBackend.Models.User;
using MoneyBackend.Services.Models.User;
using System.Linq;

namespace MoneyBackend.Extensions.User
{
    public static class LoginResultModelExtensions
    {
        public static LoginResultViewModel AsLoginResultViewModel(this LoginResultModel loginResultModel)
        {
            return new LoginResultViewModel
            {
                AccessToken = loginResultModel.AccessToken,
                CurrentEnvironmentId = loginResultModel.CurrentEnvironmentId,
                Environments = loginResultModel.Environments.Select(e => e.AsEnvironmentViewModel()),
                UserId = loginResultModel.UserId,
                UserName = loginResultModel.UserName,
            };
        }
    }
}
