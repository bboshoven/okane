using MoneyBackend.Models.Environment;
using MoneyBackend.Services.Models.Environments;

namespace MoneyBackend.Extensions.User
{
    public static class EnvironmentViewModelExtensions
    {
        public static EnvironmentModel AsEnvironmentModel(this EnvironmentViewModel environmentViewModel)
        {
            return new EnvironmentModel
            {
                ChangedAt = environmentViewModel.ChangedAt,
                Company = environmentViewModel.Company,
                CreatedAt = environmentViewModel.CreatedAt,
                DeletedAt = environmentViewModel.DeletedAt,
                Id = environmentViewModel.Id,
                Purpose = environmentViewModel.Purpose,
            };
        }
    }
}
