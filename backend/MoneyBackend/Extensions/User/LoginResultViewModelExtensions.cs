using MoneyBackend.Models.User;
using MoneyBackend.Services.Models.User;
using System.Linq;

namespace MoneyBackend.Extensions.User
{
    public static class LoginResultViewModelExtensions
    {
        public static LoginResultModel AsLoginResultModel(this LoginResultViewModel loginResultViewModel)
        {
            return new LoginResultModel
            {
                AccessToken = loginResultViewModel.AccessToken,
                CurrentEnvironmentId = loginResultViewModel.CurrentEnvironmentId,
                Environments = loginResultViewModel.Environments.Select(e => e.AsEnvironmentModel()),
                UserId = loginResultViewModel.UserId,
                UserName = loginResultViewModel.UserName,
            };
        }
    }
}
